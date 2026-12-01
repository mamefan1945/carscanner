package com.google.android.datatransport;

import defpackage.b2;
import defpackage.cs;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class Encoding {
    public final String a;

    public Encoding(String str) {
        if (str != null) {
            this.a = str;
        } else {
            cs.h("name is null");
            throw null;
        }
    }

    public static Encoding of(String str) {
        return new Encoding(str);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof Encoding)) {
            return false;
        }
        return this.a.equals(((Encoding) obj).a);
    }

    public String getName() {
        return this.a;
    }

    public final int hashCode() {
        return this.a.hashCode() ^ 1000003;
    }

    public final String toString() {
        return b2.s(new StringBuilder("Encoding{name=\""), this.a, "\"}");
    }
}
