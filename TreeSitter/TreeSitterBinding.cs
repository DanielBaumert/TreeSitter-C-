using System.Runtime.InteropServices;

namespace Minecraft.Client.Analyzer.TreeSitter;

using TSStateId = UInt16;
using TSSymbol = UInt16;
using TSFieldId = UInt16;

public struct TSLanguage;
public struct TSParser;
public struct TSTree;
public struct TSQuery;
public struct TSQueryCursor;
public struct TSLookaheadIterator;

public enum TSInputEncoding {
    TSInputEncodingUTF8,
    TSInputEncodingUTF16LE,
    TSInputEncodingUTF16BE,
    TSInputEncodingCustom
} 
public enum TSSymbolType {
    TSSymbolTypeRegular,
    TSSymbolTypeAnonymous,
    TSSymbolTypeSupertype,
    TSSymbolTypeAuxiliary,
}
public struct TSPoint {
    public uint row;
    public uint column;
}

public struct TSRange {
    public TSPoint start_point;
    public TSPoint end_point;
    public uint start_byte;
    public uint end_byte;
} 

// TODO: TSInput
[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate string ReadDelegate(ReadOnlySpan<byte> payload, uint byteIndex, TSPoint position, uint* bytesRead);

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate uint TSDecodeFunction(
    ReadOnlySpan<byte> inputString,
    uint length,
    int* codePoint
);
public unsafe class TSInput
{
    public void* Payload { get; set; }
    public ReadDelegate Read { get; set; }
    public TSInputEncoding Encoding { get; set; }
    public TSDecodeFunction Decode { get; set; }
}


unsafe struct TSParseState {
    public void *payload;
    public uint current_byte_offset;
    public bool has_error;
} 

// TODO: TSParseOptions

public enum TSLogType {
    TSLogTypeParse,
    TSLogTypeLex,
} 

// TODO: TSLogger

[UnmanagedFunctionPointer(CallingConvention.Cdecl)]
public unsafe delegate void LogDelegate(void* payload, TSLogType logType, ReadOnlySpan<byte> buffer);

public unsafe struct TSLogger
{
    public void* Payload { get; set; }
    public LogDelegate Log { get; set; 
}

public struct TSInputEdit {
    public uint start_byte;
    public uint old_end_byte;
    public uint new_end_byte;
    public TSPoint start_point;
    public TSPoint old_end_point;
    public TSPoint new_end_point;
} 

public unsafe struct TSNode
{
    public fixed uint Context[4];
    public void* Id;
    public TSTree* Tree;
}

unsafe struct TSTreeCursor {
    public void* tree;
    public void* id;
    public fixed uint context[3];
} 

public struct TSQueryCapture {
    public TSNode node;
    public uint index;
}

public enum TSQuantifier {
    TSQuantifierZero = 0, // must match the array initialization value
    TSQuantifierZeroOrOne,
    TSQuantifierZeroOrMore,
    TSQuantifierOne,
    TSQuantifierOneOrMore,
}

public unsafe struct TSQueryMatch {
    public uint id;
    public ushort pattern_index;
    public ushort capture_count;
    public TSQueryCapture* captures;
}

public enum TSQueryPredicateStepType {
    TSQueryPredicateStepTypeDone,
    TSQueryPredicateStepTypeCapture,
    TSQueryPredicateStepTypeString,
}

public struct TSQueryPredicateStep {
    public TSQueryPredicateStepType type;
    public uint value_id;
}

public enum TSQueryError {
    TSQueryErrorNone = 0,
    TSQueryErrorSyntax,
    TSQueryErrorNodeType,
    TSQueryErrorField,
    TSQueryErrorCapture,
    TSQueryErrorStructure,
    TSQueryErrorLanguage,
} 

public unsafe struct TSQueryCursorState {
    public void* payload;
    public uint current_byte_offset;
}

// TODO: TSQueryCursorOptions

public struct TSLanguageMetadata {
    public byte major_version;
    public byte minor_version;
    public byte patch_version;
}


public static unsafe partial class TreeSitter
{
    /********************/
    /* Section - Parser */
    /********************/
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_delete")]
    public static unsafe partial void ts_parser_delete(
        TSParser* self);
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_included_ranges")]
    public static unsafe partial TSRange* ts_parser_included_ranges(
        TSParser *self, 
        uint* count);
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_language")]
    public static unsafe partial TSLanguage* ts_parser_language(
        TSParser *self);
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_logger")]
    public static unsafe partial TSLogger ts_parser_logger(
        TSParser *self);
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_new")]
    public static unsafe TSParser* ts_parser_new();
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_parse")]
    public static unsafe partial TSTree* ts_parser_parse(
        TSParser* self, 
        TSTree* old_tree, 
        TSInput input);
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_parse_string")]
    public static unsafe partial TSTree* ts_parser_parse_string(
        TSParser* self,
        TSTree* old_tree, 
        ReadOnlySpan<byte> content,
        uint length);
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_parse_string_encoding")]
    public static unsafe partial TSTree* ts_parser_parse_string_encoding(
      TSParser *self,
      TSTree* old_tree,
      ReadOnlySpan<byte> content,
      uint length,
      TSInputEncoding encoding);
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_parse_with_options")]
    public static unsafe partial TSTree* ts_parser_parse_with_options(
        TSParser* self, 
        TSTree* old_tree, 
        TSInput input, 
        TSParseOptions parse_options);
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_print_dot_graphs")]
    public static unsafe partial void ts_parser_print_dot_graphs(
        TSParser *self, 
        int fd);
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_reset")]
    public static unsafe partial void ts_parser_reset(
        TSParser *self);
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_set_included_ranges")]
    public static unsafe partial void ts_parser_set_included_ranges(
        TSParser* self, 
        TSRange* ranges, 
        uint count);
 
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_set_language")]
    [return: MarshallAs()]
    public static unsafe partial bool ts_parser_set_language(
        TSParser* self, 
        TSLanguage* language);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_set_logger")]
    public static unsafe partial void ts_parser_set_logger(
        TSParser* self, 
        TSLogger logger);
    /******************/
    /* Section - Tree */
    /******************/
    [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_copy")]
    public static unsafe partial TSTree* ts_tree_copy(
        TSTree* self);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_delete")]
    public static unsafe partial void ts_tree_delete(
        TSTree* self);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_root_node")]
    public static unsafe partial TSNode ts_tree_root_node(
        TSTree* self);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_root_node_with_offset")]
    public static unsafe partial TSNode ts_tree_root_node_with_offset(
      TSTree* self,
      uint offset_bytes,
      TSPoint offset_extent);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_language")]
    public static unsafe partial TSLanguage* ts_tree_language(
        TSTree* self);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_included_ranges")]
    public static unsafe partial TSRange* ts_tree_included_ranges(
        TSTree* self,
        uint* length);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_edit")]
    public static unsafe partial void ts_tree_edit(
        TSTree* self,
        TSInputEdit* edit);
    [LibraryImport("lits_tree_get_changed_rangesbtree-sitter", EntryPoint = "")]
    public static unsafe partial TSRange* ts_tree_get_changed_ranges(
      TSTree* old_tree,
      TSTree* new_tree,
      uint* length);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_print_dot_graph")]
    public static unsafe partial void ts_tree_print_dot_graph(
        TSTree* self, 
        int file_descriptor);
    
    /******************/
    /* Section - Node */
    /******************/
    
    [LibraryImport("libtree-sitter", EntryPoint = "ts_node_type")]
    public static unsafe partial ReadOnlySpan<byte> ts_node_type(
        TSNode self);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_node_symbol")]
    public static unsafe partial TSSymbol ts_node_symbol(
        TSNode self);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_node_language")]
    public static unsafe partial TSLanguage* ts_node_language(
        TSNode self);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_node_string")]
    public static unsafe partial ReadOnlySpan<byte> ts_node_string(
        TSNode self);
    [LibraryImport("libtree-sitter", EntryPoint = "ts_node_grammar_type")]
    public static unsafe partial ReadOnylSpan<char> ts_node_grammar_type(
        TSNode self);
    //     
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_copy")]
    // public static unsafe partial void ts_tree_cursor_copy();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_current_depth")]
    // public static unsafe partial void ts_tree_cursor_current_depth();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_current_descendant_index")]
    // public static unsafe partial void ts_tree_cursor_current_descendant_index();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_current_field_id")]
    // public static unsafe partial void ts_tree_cursor_current_field_id();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_current_field_name")]
    // public static unsafe partial void ts_tree_cursor_current_field_name();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_current_node")]
    // public static unsafe partial void ts_tree_cursor_current_node();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_delete")]
    // public static unsafe partial void ts_tree_cursor_delete();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_goto_descendant")]
    // public static unsafe partial void ts_tree_cursor_goto_descendant();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_goto_first_child")]
    // public static unsafe partial void ts_tree_cursor_goto_first_child();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_goto_first_child_for_byte")]
    // public static unsafe partial void ts_tree_cursor_goto_first_child_for_byte();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_goto_first_child_for_point")]
    // public static unsafe partial void ts_tree_cursor_goto_first_child_for_point();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_goto_last_child")]
    // public static unsafe partial void ts_tree_cursor_goto_last_child();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_goto_next_sibling")]
    // public static unsafe partial void ts_tree_cursor_goto_next_sibling();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_goto_parent")]
    // public static unsafe partial void ts_tree_cursor_goto_parent();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_goto_previous_sibling")]
    // public static unsafe partial void ts_tree_cursor_goto_previous_sibling();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_new")]
    // public static unsafe partial void ts_tree_cursor_new();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_reset")]
    // public static unsafe partial void ts_tree_cursor_reset();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_tree_cursor_reset_to")]
    // public static unsafe partial void ts_tree_cursor_reset_to();
    //
    //
    //
    //
    //
    //
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_set_wasm_store")]
    // public static unsafe partial void ts_parser_set_wasm_store();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_parser_take_wasm_store")]
    // public static unsafe partial void ts_parser_take_wasm_store();
    //
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_current_calloc")]
    // public static unsafe partial void ts_current_calloc();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_current_free")]
    // public static unsafe partial void ts_current_free();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_current_malloc")]
    // public static unsafe partial void ts_current_malloc();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_current_realloc")]
    // public static unsafe partial void ts_current_realloc();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_abi_version")]
    // public static unsafe partial void ts_language_abi_version();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_copy")]
    // public static unsafe partial void ts_language_copy();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_delete")]
    // public static unsafe partial void ts_language_delete();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_field_count")]
    // public static unsafe partial void ts_language_field_count();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_field_id_for_name")]
    // public static unsafe partial void ts_language_field_id_for_name();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_field_name_for_id")]
    // public static unsafe partial void ts_language_field_name_for_id();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_is_wasm")]
    // public static unsafe partial void ts_language_is_wasm();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_metadata")]
    // public static unsafe partial void ts_language_metadata();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_name")]
    // public static unsafe partial void ts_language_name();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_next_state")]
    // public static unsafe partial void ts_language_next_state();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_state_count")]
    // public static unsafe partial void ts_language_state_count();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_subtypes")]
    // public static unsafe partial void ts_language_subtypes();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_supertypes")]
    // public static unsafe partial void ts_language_supertypes();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_symbol_count")]
    // public static unsafe partial void ts_language_symbol_count();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_symbol_for_name")]
    // public static unsafe partial void ts_language_symbol_for_name();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_symbol_name")]
    // public static unsafe partial void ts_language_symbol_name();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_symbol_type")]
    // public static unsafe partial void ts_language_symbol_type();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_language_version")]
    // public static unsafe partial void ts_language_version();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_lookahead_iterator_current_symbol")]
    // public static unsafe partial void ts_lookahead_iterator_current_symbol();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_lookahead_iterator_current_symbol_name")]
    // public static unsafe partial void ts_lookahead_iterator_current_symbol_name();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_lookahead_iterator_delete")]
    // public static unsafe partial void ts_lookahead_iterator_delete();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_lookahead_iterator_language")]
    // public static unsafe partial void ts_lookahead_iterator_language();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_lookahead_iterator_new")]
    // public static unsafe partial void ts_lookahead_iterator_new();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_lookahead_iterator_next")]
    // public static unsafe partial void ts_lookahead_iterator_next();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_lookahead_iterator_reset")]
    // public static unsafe partial void ts_lookahead_iterator_reset();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_lookahead_iterator_reset_state")]
    // public static unsafe partial void ts_lookahead_iterator_reset_state();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_child")]
    // public static unsafe partial void ts_node_child();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_child_by_field_id")]
    // public static unsafe partial void ts_node_child_by_field_id();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_child_by_field_name")]
    // public static unsafe partial void ts_node_child_by_field_name();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_child_count")]
    // public static unsafe partial void ts_node_child_count();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_child_with_descendant")]
    // public static unsafe partial void ts_node_child_with_descendant();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_descendant_count")]
    // public static unsafe partial void ts_node_descendant_count();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_descendant_for_byte_range")]
    // public static unsafe partial void ts_node_descendant_for_byte_range();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_descendant_for_point_range")]
    // public static unsafe partial void ts_node_descendant_for_point_range();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_edit")]
    // public static unsafe partial void ts_node_edit();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_end_byte")]
    // public static unsafe partial void ts_node_end_byte();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_end_point")]
    // public static unsafe partial void ts_node_end_point();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_eq")]
    // public static unsafe partial void ts_node_eq();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_field_name_for_child")]
    // public static unsafe partial void ts_node_field_name_for_child();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_field_name_for_named_child")]
    // public static unsafe partial void ts_node_field_name_for_named_child();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_first_child_for_byte")]
    // public static unsafe partial void ts_node_first_child_for_byte();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_first_named_child_for_byte")]
    // public static unsafe partial void ts_node_first_named_child_for_byte();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_grammar_symbol")]
    // public static unsafe partial void ts_node_grammar_symbol();
    //
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_has_changes")]
    // public static unsafe partial void ts_node_has_changes();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_has_error")]
    // public static unsafe partial void ts_node_has_error();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_is_error")]
    // public static unsafe partial void ts_node_is_error();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_is_extra")]
    // public static unsafe partial void ts_node_is_extra();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_is_missing")]
    // public static unsafe partial void ts_node_is_missing();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_is_named")]
    // public static unsafe partial void ts_node_is_named();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_is_null")]
    // public static unsafe partial void ts_node_is_null();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_named_child")]
    // public static unsafe partial void ts_node_named_child();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_named_child_count")]
    // public static unsafe partial void ts_node_named_child_count();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_named_descendant_for_byte_range")]
    // public static unsafe partial void ts_node_named_descendant_for_byte_range();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_named_descendant_for_point_range")]
    // public static unsafe partial void ts_node_named_descendant_for_point_range();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_next_named_sibling")]
    // public static unsafe partial void ts_node_next_named_sibling();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_next_parse_state")]
    // public static unsafe partial void ts_node_next_parse_state();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_next_sibling")]
    // public static unsafe partial void ts_node_next_sibling();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_parent")]
    // public static unsafe partial void ts_node_parent();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_parse_state")]
    // public static unsafe partial void ts_node_parse_state();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_prev_named_sibling")]
    // public static unsafe partial void ts_node_prev_named_sibling();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_prev_sibling")]
    // public static unsafe partial void ts_node_prev_sibling();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_start_byte")]
    // public static unsafe partial void ts_node_start_byte();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_node_start_point")]
    // public static unsafe partial void ts_node_start_point();
    //
    //
    //
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_capture_count")]
    // public static unsafe partial void ts_query_capture_count();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_capture_name_for_id")]
    // public static unsafe partial void ts_query_capture_name_for_id();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_capture_quantifier_for_id")]
    // public static unsafe partial void ts_query_capture_quantifier_for_id();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_delete")]
    // public static unsafe partial void ts_query_cursor_delete();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_did_exceed_match_limit")]
    // public static unsafe partial void ts_query_cursor_did_exceed_match_limit();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_exec")]
    // public static unsafe partial void ts_query_cursor_exec();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_exec_with_options")]
    // public static unsafe partial void ts_query_cursor_exec_with_options();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_match_limit")]
    // public static unsafe partial void ts_query_cursor_match_limit();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_new")]
    // public static unsafe partial void ts_query_cursor_new();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_next_capture")]
    // public static unsafe partial void ts_query_cursor_next_capture();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_next_match")]
    // public static unsafe partial void ts_query_cursor_next_match();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_remove_match")]
    // public static unsafe partial void ts_query_cursor_remove_match();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_set_byte_range")]
    // public static unsafe partial void ts_query_cursor_set_byte_range();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_set_match_limit")]
    // public static unsafe partial void ts_query_cursor_set_match_limit();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_set_max_start_depth")]
    // public static unsafe partial void ts_query_cursor_set_max_start_depth();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_set_point_range")]
    // public static unsafe partial void ts_query_cursor_set_point_range();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_set_timeout_micros")]
    // public static unsafe partial void ts_query_cursor_set_timeout_micros();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_cursor_timeout_micros")]
    // public static unsafe partial void ts_query_cursor_timeout_micros();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_delete")]
    // public static unsafe partial void ts_query_delete();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_disable_capture")]
    // public static unsafe partial void ts_query_disable_capture();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_disable_pattern")]
    // public static unsafe partial void ts_query_disable_pattern();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_end_byte_for_pattern")]
    // public static unsafe partial void ts_query_end_byte_for_pattern();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_is_pattern_guaranteed_at_step")]
    // public static unsafe partial void ts_query_is_pattern_guaranteed_at_step();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_is_pattern_non_local")]
    // public static unsafe partial void ts_query_is_pattern_non_local();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_is_pattern_rooted")]
    // public static unsafe partial void ts_query_is_pattern_rooted();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_new")]
    // public static unsafe partial void ts_query_new();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_pattern_count")]
    // public static unsafe partial void ts_query_pattern_count();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_predicates_for_pattern")]
    // public static unsafe partial void ts_query_predicates_for_pattern();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_start_byte_for_pattern")]
    // public static unsafe partial void ts_query_start_byte_for_pattern();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_string_count")]
    // public static unsafe partial void ts_query_string_count();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_query_string_value_for_id")]
    // public static unsafe partial void ts_query_string_value_for_id();
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_set_allocator")]
    // public static unsafe partial void ts_set_allocator();
    //
    // [LibraryImport("libtree-sitter", EntryPoint = "ts_wasm_store_delete")]
    // public static unsafe partial void ts_wasm_store_delete();
}