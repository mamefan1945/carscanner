package com.google.crypto.tink.shaded.protobuf;

import defpackage.kq0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h extends j {
    public int a = 0;
    public final int b;
    public final /* synthetic */ ByteString c;

    public h(ByteString byteString) {
        this.c = byteString;
        this.b = byteString.size();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString.ByteIterator
    public final byte a() {
        int i = this.a;
        if (i < this.b) {
            this.a = i + 1;
            return this.c.h(i);
        }
        kq0.p();
        return (byte) 0;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        return this.a < this.b;
    }
}
