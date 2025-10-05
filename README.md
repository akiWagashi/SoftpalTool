# SoftPalTool

the tool is a resources processing tool for softpal engine 


## Usage

- Extract Resources From Archive  
```
ToolName -ea <archive_path> [output_directory] [regex_filter]
//output_directory : if omitted, extract resources to archive_path without extension
//regex_filter     : if omitted, extract all files
```

- Write Resources To Archive  
```
ToolName -wa <source_directory> <archive_path>
```

- Extract Text From Script  
```
ToolName -es <script_directory> [output_directory]
//extract text requires  "SCRIPT.SRC" and "TEXT.DAT", which are usually located in data.pac
```

- Replace Text To New Script  
```
ToolName -ws <script_directory> <text_directory>
//the new "SCRIPT.SRC" and "TEXT.DAT" will have a prefix "UPDATED_" in <script_directory>
```

Parameters:  
  \<required\>   Required parameter  
  \[optional\]   Optional parameter  

## Notes

- extracted text maybe incomplete, you can create an issue  
- if your text contains `spaces(ascii:0x20)`, maybe failed to render when some times on my tests
- it is not recommended to use this for machine translation

