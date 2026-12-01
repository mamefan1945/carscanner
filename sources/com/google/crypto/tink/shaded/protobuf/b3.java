package com.google.crypto.tink.shaded.protobuf;

import defpackage.kq0;
import defpackage.tm1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b3 extends j {
    public final tm1 a;
    public ByteString.ByteIterator b = b();

    public b3(c3 c3Var) {
        this.a = new tm1(c3Var);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString.ByteIterator
    public final byte a() {
        ByteString.ByteIterator byteIterator = this.b;
        if (byteIterator == null) {
            kq0.p();
            return (byte) 0;
        }
        byte bA = byteIterator.a();
        if (!this.b.hasNext()) {
            this.b = b();
        }
        return bA;
    }

    /* JADX WARN: Type inference failed for: r1v4, types: [com.google.crypto.tink.shaded.protobuf.ByteString$ByteIterator] */
    public final ByteString.ByteIterator b() {
        tm1 tm1Var = this.a;
        if (tm1Var.hasNext()) {
            return tm1Var.next().iterator2();
        }
        return null;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        return this.b != null;
    }
}
