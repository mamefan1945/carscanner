package com.google.android.datatransport.runtime;

import com.google.android.datatransport.Priority;
import defpackage.cs;
import defpackage.my1;
import defpackage.td;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends TransportContext.Builder {
    public String a;
    public byte[] b;
    public Priority c;

    @Override // com.google.android.datatransport.runtime.TransportContext.Builder
    public final TransportContext build() {
        String strConcat = this.a == null ? " backendName" : "";
        if (this.c == null) {
            strConcat = strConcat.concat(" priority");
        }
        if (strConcat.isEmpty()) {
            return new td(this.a, this.b, this.c);
        }
        my1.k("Missing required properties:".concat(strConcat));
        return null;
    }

    @Override // com.google.android.datatransport.runtime.TransportContext.Builder
    public final TransportContext.Builder setBackendName(String str) {
        if (str != null) {
            this.a = str;
            return this;
        }
        cs.h("Null backendName");
        return null;
    }

    @Override // com.google.android.datatransport.runtime.TransportContext.Builder
    public final TransportContext.Builder setExtras(byte[] bArr) {
        this.b = bArr;
        return this;
    }

    @Override // com.google.android.datatransport.runtime.TransportContext.Builder
    public final TransportContext.Builder setPriority(Priority priority) {
        if (priority != null) {
            this.c = priority;
            return this;
        }
        cs.h("Null priority");
        return null;
    }
}
