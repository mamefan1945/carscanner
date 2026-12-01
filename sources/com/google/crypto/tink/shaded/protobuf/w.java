package com.google.crypto.tink.shaded.protobuf;

import androidx.work.WorkInfo;
import com.google.android.gms.measurement.api.AppMeasurementSdk;
import defpackage.br1;
import defpackage.cs;
import defpackage.p11;
import defpackage.p92;
import defpackage.w92;
import defpackage.x92;
import java.nio.BufferOverflowException;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w extends CodedOutputStream {
    public final ByteBuffer e;
    public final ByteBuffer f;
    public final long g;
    public final long h;
    public final long i;
    public final long j;
    public long k;

    public w(ByteBuffer byteBuffer) {
        super(0);
        this.e = byteBuffer;
        this.f = byteBuffer.duplicate().order(ByteOrder.LITTLE_ENDIAN);
        long jA = p92.a(byteBuffer);
        this.g = jA;
        long jPosition = ((long) byteBuffer.position()) + jA;
        this.h = jPosition;
        long jLimit = jA + ((long) byteBuffer.limit());
        this.i = jLimit;
        this.j = jLimit - 10;
        this.k = jPosition;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void flush() {
        this.e.position((int) (this.k - this.g));
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final int getTotalBytesWritten() {
        return (int) (this.k - this.h);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final int spaceLeft() {
        return (int) (this.i - this.k);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public final void write(byte[] bArr, int i, int i2) throws CodedOutputStream.OutOfSpaceException {
        long j = this.i;
        if (bArr != null && i >= 0 && i2 >= 0 && bArr.length - i2 >= i) {
            long j2 = i2;
            long j3 = j - j2;
            long j4 = this.k;
            if (j3 >= j4) {
                p92.c.b(bArr, i, j4, j2);
                this.k += j2;
                return;
            }
        }
        if (bArr != null) {
            throw new CodedOutputStream.OutOfSpaceException(String.format("Pos: %d, limit: %d, len: %d", Long.valueOf(this.k), Long.valueOf(j), Integer.valueOf(i2)));
        }
        cs.h(AppMeasurementSdk.ConditionalUserProperty.VALUE);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeBool(int i, boolean z) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 0);
        write(z ? (byte) 1 : (byte) 0);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeByteArray(int i, byte[] bArr, int i2, int i3) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 2);
        writeByteArrayNoTag(bArr, i2, i3);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeByteArrayNoTag(byte[] bArr, int i, int i2) throws CodedOutputStream.OutOfSpaceException {
        writeUInt32NoTag(i2);
        write(bArr, i, i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeByteBuffer(int i, ByteBuffer byteBuffer) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 2);
        writeUInt32NoTag(byteBuffer.capacity());
        writeRawBytes(byteBuffer);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeBytes(int i, ByteString byteString) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 2);
        writeBytesNoTag(byteString);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeBytesNoTag(ByteString byteString) throws CodedOutputStream.OutOfSpaceException {
        writeUInt32NoTag(byteString.size());
        byteString.writeTo(this);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeFixed32(int i, int i2) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 5);
        writeFixed32NoTag(i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeFixed32NoTag(int i) {
        this.f.putInt((int) (this.k - this.g), i);
        this.k += 4;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeFixed64(int i, long j) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 1);
        writeFixed64NoTag(j);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeFixed64NoTag(long j) {
        this.f.putLong((int) (this.k - this.g), j);
        this.k += 8;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeInt32(int i, int i2) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 0);
        writeInt32NoTag(i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeInt32NoTag(int i) throws CodedOutputStream.OutOfSpaceException {
        if (i >= 0) {
            writeUInt32NoTag(i);
        } else {
            writeUInt64NoTag(i);
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public final void writeLazy(byte[] bArr, int i, int i2) throws CodedOutputStream.OutOfSpaceException {
        write(bArr, i, i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeMessage(int i, MessageLite messageLite) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 2);
        writeMessageNoTag(messageLite);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeMessageNoTag(MessageLite messageLite, br1 br1Var) throws CodedOutputStream.OutOfSpaceException {
        writeUInt32NoTag(((AbstractMessageLite) messageLite).getSerializedSize(br1Var));
        br1Var.c(messageLite, this.a);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeMessageSetExtension(int i, MessageLite messageLite) throws CodedOutputStream.OutOfSpaceException {
        writeTag(1, 3);
        writeUInt32(2, i);
        writeMessage(3, messageLite);
        writeTag(1, 4);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeRawBytes(ByteBuffer byteBuffer) throws CodedOutputStream.OutOfSpaceException {
        if (byteBuffer.hasArray()) {
            write(byteBuffer.array(), byteBuffer.arrayOffset(), byteBuffer.capacity());
            return;
        }
        ByteBuffer byteBufferDuplicate = byteBuffer.duplicate();
        byteBufferDuplicate.clear();
        write(byteBufferDuplicate);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeRawMessageSetExtension(int i, ByteString byteString) throws CodedOutputStream.OutOfSpaceException {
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
        long j = this.g;
        ByteBuffer byteBuffer = this.f;
        long j2 = this.k;
        try {
            int iComputeUInt32SizeNoTag = CodedOutputStream.computeUInt32SizeNoTag(str.length() * 3);
            int iComputeUInt32SizeNoTag2 = CodedOutputStream.computeUInt32SizeNoTag(str.length());
            if (iComputeUInt32SizeNoTag2 != iComputeUInt32SizeNoTag) {
                int iC = x92.c(str);
                writeUInt32NoTag(iC);
                byteBuffer.position((int) (this.k - j));
                x92.b(byteBuffer, str);
                this.k += (long) iC;
                return;
            }
            int i = ((int) (this.k - j)) + iComputeUInt32SizeNoTag2;
            byteBuffer.position(i);
            x92.b(byteBuffer, str);
            int iPosition = byteBuffer.position() - i;
            writeUInt32NoTag(iPosition);
            this.k += (long) iPosition;
        } catch (IndexOutOfBoundsException e) {
            throw new CodedOutputStream.OutOfSpaceException(e);
        } catch (w92 e2) {
            this.k = j2;
            byteBuffer.position((int) (j2 - j));
            a(str, e2);
        } catch (IllegalArgumentException e3) {
            throw new CodedOutputStream.OutOfSpaceException(e3);
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeTag(int i, int i2) throws CodedOutputStream.OutOfSpaceException {
        writeUInt32NoTag((i << 3) | i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeUInt32(int i, int i2) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 0);
        writeUInt32NoTag(i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeUInt32NoTag(int i) throws CodedOutputStream.OutOfSpaceException {
        if (this.k <= this.j) {
            while (true) {
                int i2 = i & WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT;
                long j = this.k;
                if (i2 == 0) {
                    this.k = 1 + j;
                    p92.n(j, (byte) i);
                    return;
                } else {
                    this.k = j + 1;
                    p92.n(j, (byte) ((i | 128) & p11.ACTION_MASK));
                    i >>>= 7;
                }
            }
        } else {
            while (true) {
                long j2 = this.k;
                long j3 = this.i;
                if (j2 >= j3) {
                    throw new CodedOutputStream.OutOfSpaceException(String.format("Pos: %d, limit: %d, len: %d", Long.valueOf(j2), Long.valueOf(j3), 1));
                }
                if ((i & WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT) == 0) {
                    this.k = 1 + j2;
                    p92.n(j2, (byte) i);
                    return;
                } else {
                    this.k = j2 + 1;
                    p92.n(j2, (byte) ((i | 128) & p11.ACTION_MASK));
                    i >>>= 7;
                }
            }
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeUInt64(int i, long j) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 0);
        writeUInt64NoTag(j);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeUInt64NoTag(long j) throws CodedOutputStream.OutOfSpaceException {
        if (this.k <= this.j) {
            while (true) {
                long j2 = j & (-128);
                long j3 = this.k;
                if (j2 == 0) {
                    this.k = 1 + j3;
                    p92.n(j3, (byte) j);
                    return;
                } else {
                    this.k = j3 + 1;
                    p92.n(j3, (byte) ((((int) j) | 128) & p11.ACTION_MASK));
                    j >>>= 7;
                }
            }
        } else {
            while (true) {
                long j4 = this.k;
                long j5 = this.i;
                if (j4 >= j5) {
                    throw new CodedOutputStream.OutOfSpaceException(String.format("Pos: %d, limit: %d, len: %d", Long.valueOf(j4), Long.valueOf(j5), 1));
                }
                if ((j & (-128)) == 0) {
                    this.k = 1 + j4;
                    p92.n(j4, (byte) j);
                    return;
                } else {
                    this.k = j4 + 1;
                    p92.n(j4, (byte) ((((int) j) | 128) & p11.ACTION_MASK));
                    j >>>= 7;
                }
            }
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public final void writeLazy(ByteBuffer byteBuffer) throws CodedOutputStream.OutOfSpaceException {
        write(byteBuffer);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeByteArray(int i, byte[] bArr) throws CodedOutputStream.OutOfSpaceException {
        writeByteArray(i, bArr, 0, bArr.length);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeMessage(int i, MessageLite messageLite, br1 br1Var) throws CodedOutputStream.OutOfSpaceException {
        writeTag(i, 2);
        writeMessageNoTag(messageLite, br1Var);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream
    public final void writeMessageNoTag(MessageLite messageLite) throws CodedOutputStream.OutOfSpaceException {
        writeUInt32NoTag(messageLite.getSerializedSize());
        messageLite.writeTo(this);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public final void write(byte b) throws CodedOutputStream.OutOfSpaceException {
        long j = this.k;
        long j2 = this.i;
        if (j < j2) {
            this.k = 1 + j;
            p92.n(j, b);
            return;
        }
        throw new CodedOutputStream.OutOfSpaceException(String.format("Pos: %d, limit: %d, len: %d", Long.valueOf(j), Long.valueOf(j2), 1));
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedOutputStream, com.google.crypto.tink.shaded.protobuf.ByteOutput
    public final void write(ByteBuffer byteBuffer) throws CodedOutputStream.OutOfSpaceException {
        ByteBuffer byteBuffer2 = this.f;
        try {
            int iRemaining = byteBuffer.remaining();
            byteBuffer2.position((int) (this.k - this.g));
            byteBuffer2.put(byteBuffer);
            this.k += (long) iRemaining;
        } catch (BufferOverflowException e) {
            throw new CodedOutputStream.OutOfSpaceException(e);
        }
    }
}
