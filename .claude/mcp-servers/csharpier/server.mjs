import { fileURLToPath } from "node:url";
import path from "node:path";
import { execFile } from "node:child_process";
import { promisify } from "node:util";
import { z } from "zod";
import { tool, createSdkMcpServer } from "@anthropic-ai/claude-agent-sdk";
import { StdioServerTransport } from "@modelcontextprotocol/sdk/server/stdio.js";

const execFileAsync = promisify(execFile);

// .claude/mcp-servers/csharpier/server.mjs -> repo root is three levels up.
const REPO_ROOT = path.resolve(path.dirname(fileURLToPath(import.meta.url)), "..", "..", "..");

async function runDotnet(args) {
  try {
    const { stdout, stderr } = await execFileAsync("dotnet", args, { cwd: REPO_ROOT });
    return { exitCode: 0, output: [stdout, stderr].filter(Boolean).join("\n") };
  } catch (error) {
    // execFile rejects on non-zero exit; csharpier's own exit codes are meaningful, not just failures.
    const exitCode = typeof error.code === "number" ? error.code : 1;
    const output = [error.stdout, error.stderr].filter(Boolean).join("\n") || error.message;
    return { exitCode, output };
  }
}

const runCSharpier = tool(
  "run_csharpier",
  "Format or check formatting of this repo's C# code with CSharpier (the local dotnet tool at " +
    ".config/dotnet-tools.json). Use whenever .cs files were added or edited, instead of hand-" +
    "fixing whitespace/brace/line-wrap style.",
  {
    mode: z
      .enum(["format", "check"])
      .default("format")
      .describe(
        "'format' rewrites files in place. 'check' only reports which files are unformatted " +
          "without changing them.",
      ),
    paths: z
      .array(z.string())
      .optional()
      .describe(
        "Repo-relative file or directory paths to restrict the run to (e.g. ['src/FlappyBird/Program.cs']). " +
          "Omit to run over the whole repository.",
      ),
  },
  async ({ mode, paths }) => {
    const restore = await runDotnet(["tool", "restore"]);
    if (restore.exitCode !== 0) {
      return {
        content: [{ type: "text", text: `dotnet tool restore failed:\n${restore.output}` }],
        isError: true,
      };
    }

    const targets = paths && paths.length > 0 ? paths : ["."];
    const result = await runDotnet(["csharpier", mode, ...targets]);

    // `csharpier check` exits 1 when it finds unformatted files - that's a normal result, not a failure.
    const isRealError = mode === "format" ? result.exitCode !== 0 : result.exitCode > 1;

    return {
      content: [{ type: "text", text: result.output || "(no output)" }],
      isError: isRealError,
    };
  },
);

const server = createSdkMcpServer({
  name: "csharpier-tool",
  version: "1.0.0",
  tools: [runCSharpier],
});

await server.instance.connect(new StdioServerTransport());
