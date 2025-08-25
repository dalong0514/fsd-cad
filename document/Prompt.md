export http_proxy=http://127.0.0.1:7890
export https_proxy=http://127.0.0.1:7890

$env:HTTP_PROXY = "http://127.0.0.1:7890"
$env:HTTPS_PROXY = "http://127.0.0.1:7890"


npm i -g @anthropic-ai/claude-code

claude --dangerously-skip-permissions

stage and commit changes

---

"Think" - Basic reasoning
"Think more" - Extended reasoning
"Think a lot" - Comprehensive reasoning
"Think longer" - Extended time reasoning
"Ultrathink" - Maximum reasoning capability