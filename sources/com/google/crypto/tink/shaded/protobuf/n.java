package com.google.crypto.tink.shaded.protobuf;

import androidx.work.WorkInfo;
import defpackage.gi;
import defpackage.ki;
import defpackage.o92;
import defpackage.p92;
import defpackage.r72;
import defpackage.x92;
import java.nio.ByteBuffer;
import java.util.ArrayList;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n extends CodedInputStream {
    public final Iterable e;
    public final Iterator f;
    public ByteBuffer g;
    public final boolean h;
    public boolean i;
    public int j;
    public int k;
    public int l;
    public int m;
    public int n;
    public int o;
    public long p;
    public long q;
    public long r;
    public long s;

    public n(Iterable iterable, int i, boolean z) {
        super(0);
        this.l = Integer.MAX_VALUE;
        this.j = i;
        this.e = iterable;
        this.f = iterable.iterator();
        this.h = z;
        this.n = 0;
        this.o = 0;
        if (i != 0) {
            h();
            return;
        }
        this.g = Internal.EMPTY_BYTE_BUFFER;
        this.p = 0L;
        this.q = 0L;
        this.s = 0L;
        this.r = 0L;
    }

    public final long a() {
        return this.s - this.p;
    }

    public final void b() throws InvalidProtocolBufferException {
        if (!this.f.hasNext()) {
            throw InvalidProtocolBufferException.h();
        }
        h();
    }

    public final void c(int i, byte[] bArr) throws InvalidProtocolBufferException {
        if (i < 0 || i > f()) {
            if (i > 0) {
                throw InvalidProtocolBufferException.h();
            }
            if (i != 0) {
                throw InvalidProtocolBufferException.f();
            }
            return;
        }
        int i2 = i;
        while (i2 > 0) {
            if (a() == 0) {
                b();
            }
            int iMin = Math.min(i2, (int) a());
            long j = iMin;
            p92.e(this.p, bArr, i - i2, j);
            i2 -= iMin;
            this.p += j;
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void checkLastTagWas(int i) throws InvalidProtocolBufferException {
        if (this.m != i) {
            throw InvalidProtocolBufferException.a();
        }
    }

    public final long d() throws InvalidProtocolBufferException {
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

    public final void e() {
        int i = this.j + this.k;
        this.j = i;
        int i2 = i - this.o;
        int i3 = this.l;
        if (i2 <= i3) {
            this.k = 0;
            return;
        }
        int i4 = i2 - i3;
        this.k = i4;
        this.j = i - i4;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void enableAliasing(boolean z) {
        this.i = z;
    }

    public final int f() {
        return (int) ((((long) (this.j - this.n)) - this.p) + this.q);
    }

    public final ByteBuffer g(int i, int i2) {
        int iPosition = this.g.position();
        int iLimit = this.g.limit();
        ByteBuffer byteBuffer = this.g;
        try {
            try {
                byteBuffer.position(i);
                byteBuffer.limit(i2);
                ByteBuffer byteBufferSlice = this.g.slice();
                byteBuffer.position(iPosition);
                byteBuffer.limit(iLimit);
                return byteBufferSlice;
            } catch (IllegalArgumentException unused) {
                throw InvalidProtocolBufferException.h();
            }
        } catch (Throwable th) {
            byteBuffer.position(iPosition);
            byteBuffer.limit(iLimit);
            throw th;
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int getBytesUntilLimit() {
        int i = this.l;
        if (i == Integer.MAX_VALUE) {
            return -1;
        }
        return i - getTotalBytesRead();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int getLastTag() {
        return this.m;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int getTotalBytesRead() {
        return (int) ((((long) (this.n - this.o)) + this.p) - this.q);
    }

    public final void h() {
        ByteBuffer byteBuffer = (ByteBuffer) this.f.next();
        this.g = byteBuffer;
        this.n += (int) (this.p - this.q);
        long jPosition = byteBuffer.position();
        this.p = jPosition;
        this.q = jPosition;
        this.s = this.g.limit();
        long jA = p92.a(this.g);
        this.r = jA;
        this.p += jA;
        this.q += jA;
        this.s += jA;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final boolean isAtEnd() {
        return (((long) this.n) + this.p) - this.q == ((long) this.j);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void popLimit(int i) {
        this.l = i;
        e();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int pushLimit(int i) throws InvalidProtocolBufferException {
        if (i < 0) {
            throw InvalidProtocolBufferException.f();
        }
        int totalBytesRead = getTotalBytesRead() + i;
        int i2 = this.l;
        if (totalBytesRead > i2) {
            throw InvalidProtocolBufferException.h();
        }
        this.l = totalBytesRead;
        e();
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
        if (rawVarint32 > 0) {
            long j = rawVarint32;
            if (j <= a()) {
                if (this.h || !this.i) {
                    byte[] bArr = new byte[rawVarint32];
                    p92.e(this.p, bArr, 0L, j);
                    this.p += j;
                    return ByteBuffer.wrap(bArr);
                }
                long j2 = this.p + j;
                this.p = j2;
                long j3 = j2 - this.r;
                return g((int) (j3 - j), (int) j3);
            }
        }
        if (rawVarint32 > 0 && rawVarint32 <= f()) {
            byte[] bArr2 = new byte[rawVarint32];
            c(rawVarint32, bArr2);
            return ByteBuffer.wrap(bArr2);
        }
        if (rawVarint32 == 0) {
            return Internal.EMPTY_BYTE_BUFFER;
        }
        if (rawVarint32 < 0) {
            throw InvalidProtocolBufferException.f();
        }
        throw InvalidProtocolBufferException.h();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final ByteString readBytes() throws InvalidProtocolBufferException {
        int rawVarint32 = readRawVarint32();
        boolean z = this.h;
        if (rawVarint32 > 0) {
            long j = rawVarint32;
            long j2 = this.s;
            long j3 = this.p;
            if (j <= j2 - j3) {
                if (z && this.i) {
                    int i = (int) (j3 - this.r);
                    k kVarI = ByteString.i(g(i, rawVarint32 + i));
                    this.p += j;
                    return kVarI;
                }
                byte[] bArr = new byte[rawVarint32];
                p92.e(j3, bArr, 0L, j);
                this.p += j;
                ByteString byteString = ByteString.EMPTY;
                return new ki(bArr);
            }
        }
        if (rawVarint32 <= 0 || rawVarint32 > f()) {
            if (rawVarint32 == 0) {
                return ByteString.EMPTY;
            }
            if (rawVarint32 < 0) {
                throw InvalidProtocolBufferException.f();
            }
            throw InvalidProtocolBufferException.h();
        }
        if (!z || !this.i) {
            byte[] bArr2 = new byte[rawVarint32];
            c(rawVarint32, bArr2);
            ByteString byteString2 = ByteString.EMPTY;
            return new ki(bArr2);
        }
        ArrayList arrayList = new ArrayList();
        while (rawVarint32 > 0) {
            if (a() == 0) {
                b();
            }
            int iMin = Math.min(rawVarint32, (int) a());
            int i2 = (int) (this.p - this.r);
            arrayList.add(ByteString.i(g(i2, i2 + iMin)));
            rawVarint32 -= iMin;
            this.p += (long) iMin;
        }
        return ByteString.copyFrom(arrayList);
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
        if (a() == 0) {
            b();
        }
        long j = this.p;
        this.p = 1 + j;
        return p92.c.e(j);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final byte[] readRawBytes(int i) throws InvalidProtocolBufferException {
        if (i >= 0) {
            long j = i;
            if (j <= a()) {
                byte[] bArr = new byte[i];
                p92.e(this.p, bArr, 0L, j);
                this.p += j;
                return bArr;
            }
        }
        if (i >= 0 && i <= f()) {
            byte[] bArr2 = new byte[i];
            c(i, bArr2);
            return bArr2;
        }
        if (i > 0) {
            throw InvalidProtocolBufferException.h();
        }
        if (i == 0) {
            return Internal.EMPTY_BYTE_ARRAY;
        }
        throw InvalidProtocolBufferException.f();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int readRawLittleEndian32() {
        if (a() < 4) {
            return ((readRawByte() & r72.MAX_VALUE) << 24) | (readRawByte() & r72.MAX_VALUE) | ((readRawByte() & r72.MAX_VALUE) << 8) | ((readRawByte() & r72.MAX_VALUE) << 16);
        }
        long j = this.p;
        this.p = 4 + j;
        o92 o92Var = p92.c;
        return ((o92Var.e(j + 3) & r72.MAX_VALUE) << 24) | (o92Var.e(j) & r72.MAX_VALUE) | ((o92Var.e(1 + j) & r72.MAX_VALUE) << 8) | ((o92Var.e(2 + j) & r72.MAX_VALUE) << 16);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final long readRawLittleEndian64() throws InvalidProtocolBufferException {
        char c;
        long rawByte;
        byte rawByte2;
        if (a() >= 8) {
            long j = this.p;
            this.p = 8 + j;
            o92 o92Var = p92.c;
            c = '8';
            rawByte = (((long) o92Var.e(j)) & 255) | ((((long) o92Var.e(j + 1)) & 255) << 8) | ((((long) o92Var.e(j + 2)) & 255) << 16) | ((((long) o92Var.e(3 + j)) & 255) << 24) | ((((long) o92Var.e(4 + j)) & 255) << 32) | ((((long) o92Var.e(5 + j)) & 255) << 40) | ((((long) o92Var.e(6 + j)) & 255) << 48);
            rawByte2 = o92Var.e(j + 7);
        } else {
            c = '8';
            rawByte = (((long) readRawByte()) & 255) | ((((long) readRawByte()) & 255) << 8) | ((((long) readRawByte()) & 255) << 16) | ((((long) readRawByte()) & 255) << 24) | ((((long) readRawByte()) & 255) << 32) | ((((long) readRawByte()) & 255) << 40) | ((((long) readRawByte()) & 255) << 48);
            rawByte2 = readRawByte();
        }
        return rawByte | ((((long) rawByte2) & 255) << c);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final int readRawVarint32() {
        int i;
        long j = this.p;
        if (this.s != j) {
            long j2 = j + 1;
            o92 o92Var = p92.c;
            byte bE = o92Var.e(j);
            if (bE >= 0) {
                this.p++;
                return bE;
            }
            if (this.s - this.p >= 10) {
                long j3 = 2 + j;
                int iE = (o92Var.e(j2) << 7) ^ bE;
                if (iE < 0) {
                    i = iE ^ WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT;
                } else {
                    long j4 = 3 + j;
                    int iE2 = (o92Var.e(j3) << 14) ^ iE;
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
                                            j4 = 9 + j;
                                            if (o92Var.e(j5) < 0) {
                                                long j6 = j + 10;
                                                if (o92Var.e(j4) >= 0) {
                                                    i = i2;
                                                    j3 = j6;
                                                }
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
                this.p = j3;
                return i;
            }
        }
        return (int) d();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final long readRawVarint64() {
        long j;
        long j2;
        long j3;
        long j4 = this.p;
        if (this.s != j4) {
            long j5 = j4 + 1;
            o92 o92Var = p92.c;
            byte bE = o92Var.e(j4);
            if (bE >= 0) {
                this.p++;
                return bE;
            }
            if (this.s - this.p >= 10) {
                long j6 = 2 + j4;
                int iE = (o92Var.e(j5) << 7) ^ bE;
                if (iE < 0) {
                    j = iE ^ WorkInfo.STOP_REASON_FOREGROUND_SERVICE_TIMEOUT;
                } else {
                    long j7 = 3 + j4;
                    int iE2 = (o92Var.e(j6) << 14) ^ iE;
                    if (iE2 >= 0) {
                        j = iE2 ^ 16256;
                    } else {
                        long j8 = 4 + j4;
                        int iE3 = iE2 ^ (o92Var.e(j7) << 21);
                        if (iE3 < 0) {
                            j = (-2080896) ^ iE3;
                            j6 = j8;
                        } else {
                            long j9 = 5 + j4;
                            long jE = (((long) o92Var.e(j8)) << 28) ^ ((long) iE3);
                            if (jE >= 0) {
                                j3 = 266354560;
                            } else {
                                j7 = 6 + j4;
                                long jE2 = jE ^ (((long) o92Var.e(j9)) << 35);
                                if (jE2 < 0) {
                                    j2 = -34093383808L;
                                } else {
                                    j9 = 7 + j4;
                                    jE = jE2 ^ (((long) o92Var.e(j7)) << 42);
                                    if (jE >= 0) {
                                        j3 = 4363953127296L;
                                    } else {
                                        j7 = 8 + j4;
                                        jE2 = jE ^ (((long) o92Var.e(j9)) << 49);
                                        if (jE2 < 0) {
                                            j2 = -558586000294016L;
                                        } else {
                                            j9 = 9 + j4;
                                            long jE3 = (jE2 ^ (((long) o92Var.e(j7)) << 56)) ^ 71499008037633920L;
                                            if (jE3 < 0) {
                                                long j10 = j4 + 10;
                                                if (o92Var.e(j9) >= 0) {
                                                    j6 = j10;
                                                    j = jE3;
                                                }
                                            } else {
                                                j = jE3;
                                                j6 = j9;
                                            }
                                        }
                                    }
                                }
                                j = j2 ^ jE2;
                            }
                            j = j3 ^ jE;
                            j6 = j9;
                        }
                    }
                    j6 = j7;
                }
                this.p = j6;
                return j;
            }
        }
        return d();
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
        if (rawVarint32 > 0) {
            long j = rawVarint32;
            long j2 = this.s;
            long j3 = this.p;
            if (j <= j2 - j3) {
                byte[] bArr = new byte[rawVarint32];
                p92.e(j3, bArr, 0L, j);
                String str = new String(bArr, Internal.a);
                this.p += j;
                return str;
            }
        }
        if (rawVarint32 > 0 && rawVarint32 <= f()) {
            byte[] bArr2 = new byte[rawVarint32];
            c(rawVarint32, bArr2);
            return new String(bArr2, Internal.a);
        }
        if (rawVarint32 == 0) {
            return "";
        }
        if (rawVarint32 < 0) {
            throw InvalidProtocolBufferException.f();
        }
        throw InvalidProtocolBufferException.h();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final String readStringRequireUtf8() throws InvalidProtocolBufferException {
        int rawVarint32 = readRawVarint32();
        if (rawVarint32 > 0) {
            long j = rawVarint32;
            long j2 = this.s;
            long j3 = this.p;
            if (j <= j2 - j3) {
                String strA = x92.a(this.g, (int) (j3 - this.q), rawVarint32);
                this.p += j;
                return strA;
            }
        }
        if (rawVarint32 >= 0 && rawVarint32 <= f()) {
            byte[] bArr = new byte[rawVarint32];
            c(rawVarint32, bArr);
            return x92.a.e(0, rawVarint32, bArr);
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
            this.m = 0;
            return 0;
        }
        int rawVarint32 = readRawVarint32();
        this.m = rawVarint32;
        if (WireFormat.getTagFieldNumber(rawVarint32) != 0) {
            return this.m;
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
        this.o = (int) ((((long) this.n) + this.p) - this.q);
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
        if (tagWireType != 5) {
            throw InvalidProtocolBufferException.d();
        }
        int rawLittleEndian32 = readRawLittleEndian32();
        codedOutputStream.writeUInt32NoTag(i);
        codedOutputStream.writeFixed32NoTag(rawLittleEndian32);
        return true;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.CodedInputStream
    public final void skipRawBytes(int i) throws InvalidProtocolBufferException {
        if (i < 0 || i > (((long) (this.j - this.n)) - this.p) + this.q) {
            if (i >= 0) {
                throw InvalidProtocolBufferException.h();
            }
            throw InvalidProtocolBufferException.f();
        }
        while (i > 0) {
            if (a() == 0) {
                b();
            }
            int iMin = Math.min(i, (int) a());
            i -= iMin;
            this.p += (long) iMin;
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
    public final boolean skipField(int i) throws InvalidProtocolBufferException {
        int tagWireType = WireFormat.getTagWireType(i);
        if (tagWireType == 0) {
            for (int i2 = 0; i2 < 10; i2++) {
                if (readRawByte() >= 0) {
                    return true;
                }
            }
            throw InvalidProtocolBufferException.e();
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
        if (tagWireType == 5) {
            skipRawBytes(4);
            return true;
        }
        throw InvalidProtocolBufferException.d();
    }
}
