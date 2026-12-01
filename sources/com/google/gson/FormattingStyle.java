package com.google.gson;

import defpackage.jj1;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class FormattingStyle {
    public static final FormattingStyle COMPACT = new FormattingStyle("", "", false);
    public static final FormattingStyle PRETTY = new FormattingStyle("\n", "  ", true);
    public final String a;
    public final String b;
    public final boolean c;

    public FormattingStyle(String str, String str2, boolean z) {
        Objects.requireNonNull(str, "newline == null");
        Objects.requireNonNull(str2, "indent == null");
        if (!str.matches("[\r\n]*")) {
            jj1.h("Only combinations of \\n and \\r are allowed in newline.");
            throw null;
        }
        if (!str2.matches("[ \t]*")) {
            jj1.h("Only combinations of spaces and tabs are allowed in indent.");
            throw null;
        }
        this.a = str;
        this.b = str2;
        this.c = z;
    }

    public String getIndent() {
        return this.b;
    }

    public String getNewline() {
        return this.a;
    }

    public boolean usesSpaceAfterSeparators() {
        return this.c;
    }

    public FormattingStyle withIndent(String str) {
        return new FormattingStyle(this.a, str, this.c);
    }

    public FormattingStyle withNewline(String str) {
        return new FormattingStyle(str, this.b, this.c);
    }

    public FormattingStyle withSpaceAfterSeparators(boolean z) {
        return new FormattingStyle(this.a, this.b, z);
    }
}
