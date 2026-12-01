package com.google.crypto.tink.shaded.protobuf;

import defpackage.br1;
import defpackage.cs;
import defpackage.fo;
import defpackage.w92;
import defpackage.x92;
import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t extends fo {
    public final ByteOutput i;

    public t(ByteOutput byteOutput, int i) {
        super(i);
        if (byteOutput != null) {
            this.i = byteOutput;
        } else {
            cs.h("out");
            throw null;
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void flush() {
        if (this.g > 0) {
            h();
        }
    }

    public final void h() {
        this.i.write(this.e, 0, this.g);
        this.g = 0;
    }

    public final void i(int i) {
        if (this.f - this.g < i) {
            h();
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public final void write(ByteBuffer byteBuffer) {
        flush();
        int iRemaining = byteBuffer.remaining();
        this.i.write(byteBuffer);
        this.h += iRemaining;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeBool(int i, boolean z) {
        i(11);
        e(i, 0);
        b(z ? (byte) 1 : (byte) 0);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeByteArray(int i, byte[] bArr, int i2, int i3) {
        writeTag(i, 2);
        writeByteArrayNoTag(bArr, i2, i3);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeByteArrayNoTag(byte[] bArr, int i, int i2) {
        writeUInt32NoTag(i2);
        write(bArr, i, i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeByteBuffer(int i, ByteBuffer byteBuffer) {
        writeTag(i, 2);
        writeUInt32NoTag(byteBuffer.capacity());
        writeRawBytes(byteBuffer);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeBytes(int i, ByteString byteString) {
        writeTag(i, 2);
        writeBytesNoTag(byteString);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeBytesNoTag(ByteString byteString) {
        writeUInt32NoTag(byteString.size());
        byteString.writeTo(this);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeFixed32(int i, int i2) {
        i(14);
        e(i, 5);
        c(i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeFixed32NoTag(int i) {
        i(4);
        c(i);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeFixed64(int i, long j) {
        i(18);
        e(i, 1);
        d(j);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeFixed64NoTag(long j) {
        i(8);
        d(j);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeInt32(int i, int i2) {
        i(20);
        e(i, 0);
        if (i2 >= 0) {
            f(i2);
        } else {
            g(i2);
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeInt32NoTag(int i) {
        if (i >= 0) {
            writeUInt32NoTag(i);
        } else {
            writeUInt64NoTag(i);
        }
    }

    @Override // defpackage.fo, com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public final void writeLazy(ByteBuffer byteBuffer) {
        flush();
        int iRemaining = byteBuffer.remaining();
        this.i.writeLazy(byteBuffer);
        this.h += iRemaining;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeMessage(int i, MessageLite messageLite) {
        writeTag(i, 2);
        writeMessageNoTag(messageLite);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeMessageNoTag(MessageLite messageLite, br1 br1Var) {
        writeUInt32NoTag(((AbstractMessageLite) messageLite).getSerializedSize(br1Var));
        br1Var.c(messageLite, this.a);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeMessageSetExtension(int i, MessageLite messageLite) {
        writeTag(1, 3);
        writeUInt32(2, i);
        writeMessage(3, messageLite);
        writeTag(1, 4);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeRawBytes(ByteBuffer byteBuffer) {
        if (byteBuffer.hasArray()) {
            write(byteBuffer.array(), byteBuffer.arrayOffset(), byteBuffer.capacity());
            return;
        }
        ByteBuffer byteBufferDuplicate = byteBuffer.duplicate();
        byteBufferDuplicate.clear();
        write(byteBufferDuplicate);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeRawMessageSetExtension(int i, ByteString byteString) {
        writeTag(1, 3);
        writeUInt32(2, i);
        writeBytes(3, byteString);
        writeTag(1, 4);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeString(int i, String str) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 2);
        writeStringNoTag(str);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeStringNoTag(String str) throws CodedOutputStream.OutOfSpaceException {
        int length = str.length() * 3;
        int iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(length);
        int i = iComputeUInt32SizeNoTag + length;
        int i2 = this.f;
        if (i > i2) {
            byte[] bArr = new byte[length];
            int iH = x92.a.h(str, bArr, 0, length);
            writeUInt32NoTag(iH);
            writeLazy(bArr, 0, iH);
            return;
        }
        if (i > i2 - this.g) {
            h();
        }
        int i3 = this.g;
        try {
            int iComputeUInt32SizeNoTag2 = CodedOutputStream.computeUInt32SizeNoTag(str.length());
            byte[] bArr2 = this.e;
            if (iComputeUInt32SizeNoTag2 != iComputeUInt32SizeNoTag) {
                int iC = x92.c(str);
                f(iC);
                this.g = x92.a.h(str, bArr2, this.g, iC);
                this.h += iC;
                return;
            }
            int i4 = i3 + iComputeUInt32SizeNoTag2;
            this.g = i4;
            int iH2 = x92.a.h(str, bArr2, i4, i2 - i4);
            this.g = i3;
            int i5 = (iH2 - i3) - iComputeUInt32SizeNoTag2;
            f(i5);
            this.g = iH2;
            this.h += i5;
        } catch (IndexOutOfBoundsException e) {
            throw new CodedOutputStream.OutOfSpaceException(e);
        } catch (w92 e2) {
            this.h -= this.g - i3;
            this.g = i3;
            a(str, e2);
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeTag(int i, int i2) {
        writeUInt32NoTag((i << 3) | i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeUInt32(int i, int i2) {
        i(20);
        e(i, 0);
        f(i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeUInt32NoTag(int i) {
        i(5);
        f(i);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeUInt64(int i, long j) {
        i(20);
        e(i, 0);
        g(j);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeUInt64NoTag(long j) {
        i(10);
        g(j);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeByteArray(int i, byte[] bArr) {
        writeByteArray(i, bArr, 0, bArr.length);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeMessage(int i, MessageLite messageLite, br1 br1Var) {
        writeTag(i, 2);
        writeMessageNoTag(messageLite, br1Var);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeMessageNoTag(MessageLite messageLite) {
        writeUInt32NoTag(messageLite.getSerializedSize());
        messageLite.writeTo(this);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public final void write(byte[] bArr, int i, int i2) {
        flush();
        this.i.write(bArr, i, i2);
        this.h += i2;
    }

    @Override // defpackage.fo, com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public final void writeLazy(byte[] bArr, int i, int i2) {
        flush();
        this.i.writeLazy(bArr, i, i2);
        this.h += i2;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public final void write(byte b) {
        if (this.g == this.f) {
            h();
        }
        b(b);
    }
}
