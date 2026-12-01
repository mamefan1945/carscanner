package com.google.crypto.tink.shaded.protobuf;

import androidx.work.WorkInfo;
import defpackage.gi;
import defpackage.ki;
import defpackage.o92;
import defpackage.p92;
import defpackage.r72;
import defpackage.x92;
import java.nio.ByteBuffer;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p extends CodedInputStream {
    public final ByteBuffer e;
    public final boolean f;
    public final long g;
    public long h;
    public long i;
    public long j;
    public int k;
    public int l;
    public boolean m;
    public int n;

    public p(ByteBuffer byteBuffer, boolean z) {
        super(0);
        this.n = Integer.MAX_VALUE;
        this.e = byteBuffer;
        long jA = p92.a(byteBuffer);
        this.g = jA;
        this.h = ((long) byteBuffer.limit()) + jA;
        long jPosition = jA + ((long) byteBuffer.position());
        this.i = jPosition;
        this.j = jPosition;
        this.f = z;
    }

    public final long a() throws InvalidProtocolBufferException {
        long j = 0;
        for (int i = 0; i < 64; i += 7) {
            byte rawByte = readRawByte();
            j |= ((long) (rawByte & gi.MAX_VALUE)) << i;
            if ((rawByte & gi.MIN_VALUE) == 0) {
                return j;
            }
        }
        throw InvalidProtocolBufferException.e();
    }

    public final void b() {
        long j = this.h + ((long) this.k);
        this.h = j;
        int i = (int) (j - this.j);
        int i2 = this.n;
        if (i <= i2) {
            this.k = 0;
            return;
        }
        int i3 = i - i2;
        this.k = i3;
        this.h = j - ((long) i3);
    }

    public final int c() {
        return (int) (this.h - this.i);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void checkLastTagWas(int i) throws InvalidProtocolBufferException {
        if (this.l != i) {
            throw InvalidProtocolBufferException.a();
        }
    }

    public final ByteBuffer d(long j, long j2) {
        long j3 = this.g;
        ByteBuffer byteBuffer = this.e;
        int iPosition = byteBuffer.position();
        int iLimit = byteBuffer.limit();
        try {
            try {
                byteBuffer.position((int) (j - j3));
                byteBuffer.limit((int) (j2 - j3));
                ByteBuffer byteBufferSlice = byteBuffer.slice();
                byteBuffer.position(iPosition);
                byteBuffer.limit(iLimit);
                return byteBufferSlice;
            } catch (IllegalArgumentException e) {
                InvalidProtocolBufferException invalidProtocolBufferExceptionH = InvalidProtocolBufferException.h();
                invalidProtocolBufferExceptionH.initCause(e);
                throw invalidProtocolBufferExceptionH;
            }
        } catch (Throwable th) {
            byteBuffer.position(iPosition);
            byteBuffer.limit(iLimit);
            throw th;
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void enableAliasing(boolean z) {
        this.m = z;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int getBytesUntilLimit() {
        int i = this.n;
        if (i == Integer.MAX_VALUE) {
            return -1;
        }
        return i - getTotalBytesRead();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int getLastTag() {
        return this.l;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int getTotalBytesRead() {
        return (int) (this.i - this.j);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final boolean isAtEnd() {
        return this.i == this.h;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void popLimit(int i) {
        this.n = i;
        b();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int pushLimit(int i) throws InvalidProtocolBufferException {
        if (i < 0) {
            throw InvalidProtocolBufferException.f();
        }
        int totalBytesRead = getTotalBytesRead() + i;
        int i2 = this.n;
        if (totalBytesRead > i2) {
            throw InvalidProtocolBufferException.h();
        }
        this.n = totalBytesRead;
        b();
        return i2;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final boolean readBool() {
        return readRawVarint64() != 0;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final byte[] readByteArray() {
        return readRawBytes(readRawVarint32());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final ByteBuffer readByteBuffer() throws InvalidProtocolBufferException {
        int rawVarint32 = readRawVarint32();
        if (rawVarint32 <= 0 || rawVarint32 > c()) {
            if (rawVarint32 == 0) {
                return Internal.EMPTY_BYTE_BUFFER;
            }
            if (rawVarint32 < 0) {
                throw InvalidProtocolBufferException.f();
            }
            throw InvalidProtocolBufferException.h();
        }
        if (this.f || !this.m) {
            byte[] bArr = new byte[rawVarint32];
            long j = rawVarint32;
            p92.e(this.i, bArr, 0L, j);
            this.i += j;
            return ByteBuffer.wrap(bArr);
        }
        long j2 = this.i;
        long j3 = rawVarint32;
        ByteBuffer byteBufferD = d(j2, j2 + j3);
        this.i += j3;
        return byteBufferD;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final ByteString readBytes() throws InvalidProtocolBufferException {
        int rawVarint32 = readRawVarint32();
        if (rawVarint32 <= 0 || rawVarint32 > c()) {
            if (rawVarint32 == 0) {
                return ByteString.EMPTY;
            }
            if (rawVarint32 < 0) {
                throw InvalidProtocolBufferException.f();
            }
            throw InvalidProtocolBufferException.h();
        }
        if (this.f && this.m) {
            long j = this.i;
            long j2 = rawVarint32;
            ByteBuffer byteBufferD = d(j, j + j2);
            this.i += j2;
            return ByteString.i(byteBufferD);
        }
        byte[] bArr = new byte[rawVarint32];
        long j3 = rawVarint32;
        p92.e(this.i, bArr, 0L, j3);
        this.i += j3;
        ByteString byteString = ByteString.EMPTY;
        return new ki(bArr);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final double readDouble() {
        return Double.longBitsToDouble(readRawLittleEndian64());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int readEnum() {
        return readRawVarint32();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int readFixed32() {
        return readRawLittleEndian32();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final long readFixed64() {
        return readRawLittleEndian64();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final float readFloat() {
        return Float.intBitsToFloat(readRawLittleEndian32());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final MessageLite readGroup(int i, Parser parser, ExtensionRegistryLite extensionRegistryLite) throws InvalidProtocolBufferException {
        checkRecursionLimit();
        this.a++;
        MessageLite messageLite = (MessageLite) parser.parsePartialFrom(this, extensionRegistryLite);
        checkLastTagWas((i << 3) | 4);
        this.a--;
        return messageLite;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int readInt32() {
        return readRawVarint32();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final long readInt64() {
        return readRawVarint64();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final MessageLite readMessage(Parser parser, ExtensionRegistryLite extensionRegistryLite) throws InvalidProtocolBufferException {
        int rawVarint32 = readRawVarint32();
        checkRecursionLimit();
        int iPushLimit = pushLimit(rawVarint32);
        this.a++;
        MessageLite messageLite = (MessageLite) parser.parsePartialFrom(this, extensionRegistryLite);
        checkLastTagWas(0);
        this.a--;
        if (getBytesUntilLimit() != 0) {
            throw InvalidProtocolBufferException.h();
        }
        popLimit(iPushLimit);
        return messageLite;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final byte readRawByte() throws InvalidProtocolBufferException {
        long j = this.i;
        if (j == this.h) {
            throw InvalidProtocolBufferException.h();
        }
        this.i = 1 + j;
        return p92.c.e(j);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final byte[] readRawBytes(int i) throws InvalidProtocolBufferException {
        if (i < 0 || i > c()) {
            if (i > 0) {
                throw InvalidProtocolBufferException.h();
            }
            if (i == 0) {
                return Internal.EMPTY_BYTE_ARRAY;
            }
            throw InvalidProtocolBufferException.f();
        }
        byte[] bArr = new byte[i];
        long j = this.i;
        long j2 = i;
        d(j, j + j2).get(bArr);
        this.i += j2;
        return bArr;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int readRawLittleEndian32() throws InvalidProtocolBufferException {
        long j = this.i;
        if (this.h - j < 4) {
            throw InvalidProtocolBufferException.h();
        }
        this.i = 4 + j;
        o92 o92Var = p92.c;
        return ((o92Var.e(j + 3) & r72.MAX_VALUE) << 24) | (o92Var.e(j) & r72.MAX_VALUE) | ((o92Var.e(1 + j) & r72.MAX_VALUE) << 8) | ((o92Var.e(2 + j) & r72.MAX_VALUE) << 16);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final long readRawLittleEndian64() throws InvalidProtocolBufferException {
        long j = this.i;
        if (this.h - j < 8) {
            throw InvalidProtocolBufferException.h();
        }
        this.i = 8 + j;
        o92 o92Var = p92.c;
        return ((((long) o92Var.e(j + 7)) & 255) << 56) | (((long) o92Var.e(j)) & 255) | ((((long) o92Var.e(1 + j)) & 255) << 8) | ((((long) o92Var.e(2 + j)) & 255) << 16) | ((((long) o92Var.e(3 + j)) & 255) << 24) | ((((long) o92Var.e(4 + j)) & 255) << 32) | ((((long) o92Var.e(5 + j)) & 255) << 40) | ((((long) o92Var.e(6 + j)) & 255) << 48);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int readRawVarint32() {
        int i;
        long j = this.i;
        if (this.h != j) {
            long j2 = 1 + j;
            o92 o92Var = p92.c;
            byte bE = o92Var.e(j);
            if (bE >= 0) {
                this.i = j2;
                return bE;
            }
            if (this.h - j2 >= 9) {
                long j3 = 2 + j;
                int iE = (o92Var.e(j2) << 7) ^ bE;
                if (iE < 0) {
                    i = iE ^ WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT;
                } else {
                    long j4 = 3 + j;
                    int iE2 = iE ^ (o92Var.e(j3) << 14);
                    if (iE2 >= 0) {
                        i = iE2 ^ 16256;
                    } else {
                        long j5 = 4 + j;
                        int iE3 = iE2 ^ (o92Var.e(j4) << 21);
                        if (iE3 < 0) {
                            i = (-2080896) ^ iE3;
                        } else {
                            j4 = 5 + j;
                            byte bE2 = o92Var.e(j5);
                            int i2 = (iE3 ^ (bE2 << 28)) ^ 266354560;
                            if (bE2 < 0) {
                                j5 = 6 + j;
                                if (o92Var.e(j4) < 0) {
                                    j4 = 7 + j;
                                    if (o92Var.e(j5) < 0) {
                                        j5 = 8 + j;
                                        if (o92Var.e(j4) < 0) {
                                            long j6 = 9 + j;
                                            if (o92Var.e(j5) < 0) {
                                                long j7 = j + 10;
                                                if (o92Var.e(j6) >= 0) {
                                                    j3 = j7;
                                                    i = i2;
                                                }
                                            } else {
                                                i = i2;
                                                j3 = j6;
                                            }
                                        }
                                    }
                                }
                                i = i2;
                            }
                            i = i2;
                        }
                        j3 = j5;
                    }
                    j3 = j4;
                }
                this.i = j3;
                return i;
            }
        }
        return (int) a();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final long readRawVarint64() {
        long j;
        long j2;
        long j3;
        long j4 = this.i;
        if (this.h != j4) {
            long j5 = 1 + j4;
            o92 o92Var = p92.c;
            byte bE = o92Var.e(j4);
            if (bE >= 0) {
                this.i = j5;
                return bE;
            }
            if (this.h - j5 >= 9) {
                long j6 = 2 + j4;
                int iE = (o92Var.e(j5) << 7) ^ bE;
                if (iE < 0) {
                    j = iE ^ WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT;
                } else {
                    long j7 = 3 + j4;
                    int iE2 = iE ^ (o92Var.e(j6) << 14);
                    if (iE2 >= 0) {
                        j = iE2 ^ 16256;
                    } else {
                        long j8 = 4 + j4;
                        int iE3 = iE2 ^ (o92Var.e(j7) << 21);
                        if (iE3 < 0) {
                            j = (-2080896) ^ iE3;
                            j6 = j8;
                        } else {
                            j7 = 5 + j4;
                            long jE = ((long) iE3) ^ (((long) o92Var.e(j8)) << 28);
                            if (jE >= 0) {
                                j3 = 266354560;
                            } else {
                                long j9 = 6 + j4;
                                long jE2 = jE ^ (((long) o92Var.e(j7)) << 35);
                                if (jE2 < 0) {
                                    j2 = -34093383808L;
                                } else {
                                    j7 = 7 + j4;
                                    jE = jE2 ^ (((long) o92Var.e(j9)) << 42);
                                    if (jE >= 0) {
                                        j3 = 4363953127296L;
                                    } else {
                                        j9 = 8 + j4;
                                        jE2 = jE ^ (((long) o92Var.e(j7)) << 49);
                                        if (jE2 < 0) {
                                            j2 = -558586000294016L;
                                        } else {
                                            long j10 = 9 + j4;
                                            long jE3 = (jE2 ^ (((long) o92Var.e(j9)) << 56)) ^ 71499008037633920L;
                                            if (jE3 < 0) {
                                                long j11 = j4 + 10;
                                                if (o92Var.e(j10) >= 0) {
                                                    j6 = j11;
                                                    j = jE3;
                                                }
                                            } else {
                                                j = jE3;
                                                j6 = j10;
                                            }
                                        }
                                    }
                                }
                                j = j2 ^ jE2;
                                j6 = j9;
                            }
                            j = j3 ^ jE;
                        }
                    }
                    j6 = j7;
                }
                this.i = j6;
                return j;
            }
        }
        return a();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int readSFixed32() {
        return readRawLittleEndian32();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final long readSFixed64() {
        return readRawLittleEndian64();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int readSInt32() {
        return CodedInputStream.decodeZigZag32(readRawVarint32());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final long readSInt64() {
        return CodedInputStream.decodeZigZag64(readRawVarint64());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final String readString() throws InvalidProtocolBufferException {
        int rawVarint32 = readRawVarint32();
        if (rawVarint32 <= 0 || rawVarint32 > c()) {
            if (rawVarint32 == 0) {
                return "";
            }
            if (rawVarint32 < 0) {
                throw InvalidProtocolBufferException.f();
            }
            throw InvalidProtocolBufferException.h();
        }
        byte[] bArr = new byte[rawVarint32];
        long j = rawVarint32;
        p92.e(this.i, bArr, 0L, j);
        String str = new String(bArr, Internal.a);
        this.i += j;
        return str;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final String readStringRequireUtf8() throws InvalidProtocolBufferException {
        int rawVarint32 = readRawVarint32();
        if (rawVarint32 > 0 && rawVarint32 <= c()) {
            String strA = x92.a(this.e, (int) (this.i - this.g), rawVarint32);
            this.i += (long) rawVarint32;
            return strA;
        }
        if (rawVarint32 == 0) {
            return "";
        }
        if (rawVarint32 <= 0) {
            throw InvalidProtocolBufferException.f();
        }
        throw InvalidProtocolBufferException.h();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int readTag() throws InvalidProtocolBufferException {
        if (isAtEnd()) {
            this.l = 0;
            return 0;
        }
        int rawVarint32 = readRawVarint32();
        this.l = rawVarint32;
        if (WireFormat.getTagFieldNumber(rawVarint32) != 0) {
            return this.l;
        }
        throw InvalidProtocolBufferException.b();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int readUInt32() {
        return readRawVarint32();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final long readUInt64() {
        return readRawVarint64();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void readUnknownGroup(int i, MessageLite.Builder builder) throws InvalidProtocolBufferException {
        readGroup(i, builder, ExtensionRegistryLite.getEmptyRegistry());
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void resetSizeCounter() {
        this.j = this.i;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final boolean skipField(int i) throws InvalidProtocolBufferException {
        int tagWireType = WireFormat.getTagWireType(i);
        int i2 = 0;
        if (tagWireType == 0) {
            if (c() < 10) {
                while (i2 < 10) {
                    if (readRawByte() < 0) {
                        i2++;
                    }
                }
                throw InvalidProtocolBufferException.e();
            }
            while (i2 < 10) {
                long j = this.i;
                this.i = 1 + j;
                if (p92.c.e(j) < 0) {
                    i2++;
                }
            }
            throw InvalidProtocolBufferException.e();
            return true;
        }
        if (tagWireType == 1) {
            skipRawBytes(8);
            return true;
        }
        if (tagWireType == 2) {
            skipRawBytes(readRawVarint32());
            return true;
        }
        if (tagWireType == 3) {
            skipMessage();
            checkLastTagWas((WireFormat.getTagFieldNumber(i) << 3) | 4);
            return true;
        }
        if (tagWireType == 4) {
            return false;
        }
        if (tagWireType != 5) {
            throw InvalidProtocolBufferException.d();
        }
        skipRawBytes(4);
        return true;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void skipRawBytes(int i) throws InvalidProtocolBufferException {
        if (i >= 0 && i <= c()) {
            this.i += (long) i;
        } else {
            if (i >= 0) {
                throw InvalidProtocolBufferException.h();
            }
            throw InvalidProtocolBufferException.f();
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void readGroup(int i, MessageLite.Builder builder, ExtensionRegistryLite extensionRegistryLite) throws InvalidProtocolBufferException {
        checkRecursionLimit();
        this.a++;
        builder.mergeFrom(this, extensionRegistryLite);
        checkLastTagWas((i << 3) | 4);
        this.a--;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void readMessage(MessageLite.Builder builder, ExtensionRegistryLite extensionRegistryLite) throws InvalidProtocolBufferException {
        int rawVarint32 = readRawVarint32();
        checkRecursionLimit();
        int iPushLimit = pushLimit(rawVarint32);
        this.a++;
        builder.mergeFrom(this, extensionRegistryLite);
        checkLastTagWas(0);
        this.a--;
        if (getBytesUntilLimit() == 0) {
            popLimit(iPushLimit);
            return;
        }
        throw InvalidProtocolBufferException.h();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final boolean skipField(int i, CodedOutputStream codedOutputStream) throws InvalidProtocolBufferException {
        int tagWireType = WireFormat.getTagWireType(i);
        if (tagWireType == 0) {
            long rawVarint64 = readRawVarint64();
            codedOutputStream.writeUInt32NoTag(i);
            codedOutputStream.writeUInt64NoTag(rawVarint64);
            return true;
        }
        if (tagWireType == 1) {
            long rawLittleEndian64 = readRawLittleEndian64();
            codedOutputStream.writeUInt32NoTag(i);
            codedOutputStream.writeFixed64NoTag(rawLittleEndian64);
            return true;
        }
        if (tagWireType == 2) {
            ByteString bytes = readBytes();
            codedOutputStream.writeUInt32NoTag(i);
            codedOutputStream.writeBytesNoTag(bytes);
            return true;
        }
        if (tagWireType == 3) {
            codedOutputStream.writeUInt32NoTag(i);
            skipMessage(codedOutputStream);
            int tagFieldNumber = (WireFormat.getTagFieldNumber(i) << 3) | 4;
            checkLastTagWas(tagFieldNumber);
            codedOutputStream.writeUInt32NoTag(tagFieldNumber);
            return true;
        }
        if (tagWireType == 4) {
            return false;
        }
        if (tagWireType == 5) {
            int rawLittleEndian32 = readRawLittleEndian32();
            codedOutputStream.writeUInt32NoTag(i);
            codedOutputStream.writeFixed32NoTag(rawLittleEndian32);
            return true;
        }
        throw InvalidProtocolBufferException.d();
    }
}
