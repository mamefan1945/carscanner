package com.google.crypto.tink.shaded.protobuf;

import defpackage.br1;
import defpackage.ki2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y implements ki2 {
    public final CodedOutputStream a;

    public y(CodedOutputStream codedOutputStream) {
        Internal.a(codedOutputStream, "output");
        this.a = codedOutputStream;
        codedOutputStream.a = this;
    }

    public final void a(int i, ByteString byteString) {
        this.a.writeBytes(i, byteString);
    }

    public final void b(int i, int i2) {
        this.a.writeFixed32(i, i2);
    }

    public final void c(int i, long j) {
        this.a.writeFixed64(i, j);
    }

    public final void d(int i, Object obj, br1 br1Var) {
        this.a.writeGroup(i, (MessageLite) obj, br1Var);
    }

    public final void e(int i, int i2) {
        this.a.writeInt32(i, i2);
    }

    public final void f(int i, long j) {
        this.a.writeInt64(i, j);
    }

    public final void g(int i, Object obj, br1 br1Var) {
        this.a.writeMessage(i, (MessageLite) obj, br1Var);
    }

    public final void h(int i, Object obj) {
        boolean z = obj instanceof ByteString;
        CodedOutputStream codedOutputStream = this.a;
        if (z) {
            codedOutputStream.writeRawMessageSetExtension(i, (ByteString) obj);
        } else {
            codedOutputStream.writeMessageSetExtension(i, (MessageLite) obj);
        }
    }
}
