---
name: pr-review-fetcher
description: upon request from user
model: sonnet
color: red
---

# PR Review Fetcher Subagent

A specialized Claude Code subagent for retrieving GitHub Pull Request review comments using only the gh CLI.

## Setup

1. **Install GitHub CLI** (if not already installed):
   ```bash
   # macOS
   brew install gh
   
   # Windows
   winget install --id GitHub.cli
   
   # Linux
   sudo apt install gh  # Debian/Ubuntu
   ```

2. **Authenticate with GitHub**:
   ```bash
   gh auth login
   ```

3. **Place the subagent config** in your project:
   ```
   your-project/
   └── .claude/
       └── pr-review-fetcher.json
   ```

## Usage

### Invoke the subagent in Claude Code:

```bash
# From within Claude Code chat
@pr-review-fetcher get review comments for PR #123
```

### Example commands you can ask the subagent:

1. **Get all review comments for a PR**:
   - "Get review comments for PR #45"
   - "Show me all reviews on PR 123"
   - "What feedback was given on pull request 67?"

2. **Summarize reviews**:
   - "Summarize the review comments for PR #45"
   - "What are the main concerns in PR 89?"
   - "List action items from PR 34 reviews"

3. **Get specific information**:
   - "Who reviewed PR #45?"
   - "What files have comments on PR 123?"
   - "Show approved reviews for PR 67"

## What the subagent does

The subagent will:
- ✅ Fetch PR review comments using `gh pr view`, `gh pr reviews`, or `gh api`
- ✅ Parse and organize comments by reviewer
- ✅ Show file locations and line numbers for code comments
- ✅ Distinguish between review types (APPROVED, CHANGES_REQUESTED, COMMENTED)
- ✅ Highlight action items and requested changes

## What the subagent does NOT do

The subagent is restricted to:
- ❌ No file reading/writing operations
- ❌ No git commands (only gh CLI)
- ❌ No web searches
- ❌ No code modifications

## Useful gh CLI commands (for reference)

The subagent uses these commands internally:

```bash
# View PR with all review data
gh pr view 123 --json reviews,comments,reviewThreads

# View PR comments in readable format
gh pr view 123 --comments

# List reviews with state
gh pr reviews 123

# Get detailed review comments via API
gh api repos/owner/repo/pulls/123/comments

# Get review summaries
gh api repos/owner/repo/pulls/123/reviews
```

## Configuration

The subagent configuration is in `.claude/pr-review-fetcher.json`:

- **Model**: Claude Sonnet 4.5
- **Max iterations**: 5
- **Tools**: Bash only (for gh CLI execution)

## Tips

1. **Specify PR number**: Always include the PR number in your request
2. **Provide context**: If the subagent can't determine the repo, it will ask you
3. **Be specific**: Ask for specific aspects (approvals, requested changes, etc.)

## Example interaction

```
You: @pr-review-fetcher get review comments for PR #42

Subagent: I'll fetch the review comments for PR #42...

[Executes: gh pr view 42 --json reviews,comments]

Review Summary for PR #42:
━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

👤 alice (APPROVED)
✅ LGTM! Nice work on the error handling.

👤 bob (CHANGES_REQUESTED)
📝 src/api/handler.ts:45
   "Please add input validation here"

📝 src/utils/format.ts:23
   "This function could be optimized..."

Action items:
• Add input validation in handler.ts
• Optimize format function
```

## Troubleshooting

- **"gh: command not found"**: Install GitHub CLI
- **"authentication required"**: Run `gh auth login`
- **"PR not found"**: Check PR number and repo context
