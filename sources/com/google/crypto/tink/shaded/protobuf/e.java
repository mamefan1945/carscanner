package com.google.crypto.tink.shaded.protobuf;

import androidx.tracing.Trace;
import defpackage.ab;
import defpackage.br1;
import defpackage.gi;
import defpackage.r72;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class e {
    public static int a(byte[] bArr, int i, ab abVar) {
        int iR = r(bArr, i, abVar);
        int i2 = abVar.int1;
        if (i2 < 0) {
            throw InvalidProtocolBufferException.f();
        }
        if (i2 > bArr.length - iR) {
            throw InvalidProtocolBufferException.h();
        }
        if (i2 == 0) {
            abVar.object1 = ByteString.EMPTY;
            return iR;
        }
        abVar.object1 = ByteString.copyFrom(bArr, iR, i2);
        return iR + i2;
    }

    public static int b(int i, byte[] bArr) {
        return ((bArr[i + 3] & r72.MAX_VALUE) << 24) | (bArr[i] & r72.MAX_VALUE) | ((bArr[i + 1] & r72.MAX_VALUE) << 8) | ((bArr[i + 2] & r72.MAX_VALUE) << 16);
    }

    public static long c(int i, byte[] bArr) {
        return ((((long) bArr[i + 7]) & 255) << 56) | (((long) bArr[i]) & 255) | ((((long) bArr[i + 1]) & 255) << 8) | ((((long) bArr[i + 2]) & 255) << 16) | ((((long) bArr[i + 3]) & 255) << 24) | ((((long) bArr[i + 4]) & 255) << 32) | ((((long) bArr[i + 5]) & 255) << 40) | ((((long) bArr[i + 6]) & 255) << 48);
    }

    public static int d(br1 br1Var, byte[] bArr, int i, int i2, int i3, ab abVar) {
        Object objJ = br1Var.j();
        int iU = u(objJ, br1Var, bArr, i, i2, i3, abVar);
        br1Var.b(objJ);
        abVar.object1 = objJ;
        return iU;
    }

    public static int e(br1 br1Var, byte[] bArr, int i, int i2, ab abVar) {
        Object objJ = br1Var.j();
        int iV = v(objJ, br1Var, bArr, i, i2, abVar);
        br1Var.b(objJ);
        abVar.object1 = objJ;
        return iV;
    }

    public static int f(br1 br1Var, int i, byte[] bArr, int i2, int i3, Internal.ProtobufList protobufList, ab abVar) {
        int iE = e(br1Var, bArr, i2, i3, abVar);
        protobufList.add(abVar.object1);
        while (iE < i3) {
            int iR = r(bArr, iE, abVar);
            if (i != abVar.int1) {
                break;
            }
            iE = e(br1Var, bArr, iR, i3, abVar);
            protobufList.add(abVar.object1);
        }
        return iE;
    }

    public static int g(byte[] bArr, int i, Internal.ProtobufList protobufList, ab abVar) {
        g gVar = (g) protobufList;
        int iR = r(bArr, i, abVar);
        int i2 = abVar.int1 + iR;
        while (iR < i2) {
            iR = t(bArr, iR, abVar);
            gVar.d(abVar.long1 != 0);
        }
        if (iR == i2) {
            return iR;
        }
        throw InvalidProtocolBufferException.h();
    }

    public static int h(byte[] bArr, int i, Internal.ProtobufList protobufList, ab abVar) {
        j1 j1Var = (j1) protobufList;
        int iR = r(bArr, i, abVar);
        int i2 = abVar.int1 + iR;
        while (iR < i2) {
            j1Var.d(Double.longBitsToDouble(c(iR, bArr)));
            iR += 8;
        }
        if (iR == i2) {
            return iR;
        }
        throw InvalidProtocolBufferException.h();
    }

    public static int i(byte[] bArr, int i, Internal.ProtobufList protobufList, ab abVar) {
        e2 e2Var = (e2) protobufList;
        int iR = r(bArr, i, abVar);
        int i2 = abVar.int1 + iR;
        while (iR < i2) {
            e2Var.c(b(iR, bArr));
            iR += 4;
        }
        if (iR == i2) {
            return iR;
        }
        throw InvalidProtocolBufferException.h();
    }

    public static int j(byte[] bArr, int i, Internal.ProtobufList protobufList, ab abVar) {
        o2 o2Var = (o2) protobufList;
        int iR = r(bArr, i, abVar);
        int i2 = abVar.int1 + iR;
        while (iR < i2) {
            o2Var.d(c(iR, bArr));
            iR += 8;
        }
        if (iR == i2) {
            return iR;
        }
        throw InvalidProtocolBufferException.h();
    }

    public static int k(byte[] bArr, int i, Internal.ProtobufList protobufList, ab abVar) {
        y1 y1Var = (y1) protobufList;
        int iR = r(bArr, i, abVar);
        int i2 = abVar.int1 + iR;
        while (iR < i2) {
            y1Var.d(Float.intBitsToFloat(b(iR, bArr)));
            iR += 4;
        }
        if (iR == i2) {
            return iR;
        }
        throw InvalidProtocolBufferException.h();
    }

    public static int l(byte[] bArr, int i, Internal.ProtobufList protobufList, ab abVar) {
        e2 e2Var = (e2) protobufList;
        int iR = r(bArr, i, abVar);
        int i2 = abVar.int1 + iR;
        while (iR < i2) {
            iR = r(bArr, iR, abVar);
            e2Var.c(CodedInputStream.decodeZigZag32(abVar.int1));
        }
        if (iR == i2) {
            return iR;
        }
        throw InvalidProtocolBufferException.h();
    }

    public static int m(byte[] bArr, int i, Internal.ProtobufList protobufList, ab abVar) {
        o2 o2Var = (o2) protobufList;
        int iR = r(bArr, i, abVar);
        int i2 = abVar.int1 + iR;
        while (iR < i2) {
            iR = t(bArr, iR, abVar);
            o2Var.d(CodedInputStream.decodeZigZag64(abVar.long1));
        }
        if (iR == i2) {
            return iR;
        }
        throw InvalidProtocolBufferException.h();
    }

    public static int n(byte[] bArr, int i, Internal.ProtobufList protobufList, ab abVar) {
        e2 e2Var = (e2) protobufList;
        int iR = r(bArr, i, abVar);
        int i2 = abVar.int1 + iR;
        while (iR < i2) {
            iR = r(bArr, iR, abVar);
            e2Var.c(abVar.int1);
        }
        if (iR == i2) {
            return iR;
        }
        throw InvalidProtocolBufferException.h();
    }

    public static int o(byte[] bArr, int i, ab abVar) {
        int iR = r(bArr, i, abVar);
        int i2 = abVar.int1;
        if (i2 < 0) {
            throw InvalidProtocolBufferException.f();
        }
        if (i2 == 0) {
            abVar.object1 = "";
            return iR;
        }
        abVar.object1 = new String(bArr, iR, i2, Internal.a);
        return iR + i2;
    }

    public static int p(int i, byte[] bArr, int i2, int i3, UnknownFieldSetLite unknownFieldSetLite, ab abVar) {
        if (WireFormat.getTagFieldNumber(i) == 0) {
            throw InvalidProtocolBufferException.b();
        }
        int tagWireType = WireFormat.getTagWireType(i);
        if (tagWireType == 0) {
            int iT = t(bArr, i2, abVar);
            unknownFieldSetLite.f(i, Long.valueOf(abVar.long1));
            return iT;
        }
        if (tagWireType == 1) {
            unknownFieldSetLite.f(i, Long.valueOf(c(i2, bArr)));
            return i2 + 8;
        }
        if (tagWireType == 2) {
            int iR = r(bArr, i2, abVar);
            int i4 = abVar.int1;
            if (i4 < 0) {
                throw InvalidProtocolBufferException.f();
            }
            if (i4 > bArr.length - iR) {
                throw InvalidProtocolBufferException.h();
            }
            if (i4 == 0) {
                unknownFieldSetLite.f(i, ByteString.EMPTY);
            } else {
                unknownFieldSetLite.f(i, ByteString.copyFrom(bArr, iR, i4));
            }
            return iR + i4;
        }
        if (tagWireType != 3) {
            if (tagWireType != 5) {
                throw InvalidProtocolBufferException.b();
            }
            unknownFieldSetLite.f(i, Integer.valueOf(b(i2, bArr)));
            return i2 + 4;
        }
        UnknownFieldSetLite unknownFieldSetLiteE = UnknownFieldSetLite.e();
        int i5 = (i & (-8)) | 4;
        int i6 = abVar.recursionDepth + 1;
        abVar.recursionDepth = i6;
        if (i6 >= 100) {
            throw new InvalidProtocolBufferException("Protocol message had too many levels of nesting.  May be malicious.  Use setRecursionLimit() to increase the recursion depth limit.");
        }
        int i7 = 0;
        while (i2 < i3) {
            int iR2 = r(bArr, i2, abVar);
            i7 = abVar.int1;
            if (i7 == i5) {
                i2 = iR2;
                break;
            }
            i2 = p(i7, bArr, iR2, i3, unknownFieldSetLiteE, abVar);
        }
        abVar.recursionDepth--;
        if (i2 > i3 || i7 != i5) {
            throw InvalidProtocolBufferException.g();
        }
        unknownFieldSetLite.f(i, unknownFieldSetLiteE);
        return i2;
    }

    public static int q(int i, byte[] bArr, int i2, ab abVar) {
        int i3 = i & Trace.MAX_TRACE_LABEL_LENGTH;
        int i4 = i2 + 1;
        byte b = bArr[i2];
        if (b >= 0) {
            abVar.int1 = i3 | (b << 7);
            return i4;
        }
        int i5 = i3 | ((b & gi.MAX_VALUE) << 7);
        int i6 = i2 + 2;
        byte b2 = bArr[i4];
        if (b2 >= 0) {
            abVar.int1 = i5 | (b2 << 14);
            return i6;
        }
        int i7 = i5 | ((b2 & gi.MAX_VALUE) << 14);
        int i8 = i2 + 3;
        byte b3 = bArr[i6];
        if (b3 >= 0) {
            abVar.int1 = i7 | (b3 << 21);
            return i8;
        }
        int i9 = i7 | ((b3 & gi.MAX_VALUE) << 21);
        int i10 = i2 + 4;
        byte b4 = bArr[i8];
        if (b4 >= 0) {
            abVar.int1 = i9 | (b4 << 28);
            return i10;
        }
        int i11 = i9 | ((b4 & gi.MAX_VALUE) << 28);
        while (true) {
            int i12 = i10 + 1;
            if (bArr[i10] >= 0) {
                abVar.int1 = i11;
                return i12;
            }
            i10 = i12;
        }
    }

    public static int r(byte[] bArr, int i, ab abVar) {
        int i2 = i + 1;
        byte b = bArr[i];
        if (b < 0) {
            return q(b, bArr, i2, abVar);
        }
        abVar.int1 = b;
        return i2;
    }

    public static int s(int i, byte[] bArr, int i2, int i3, Internal.ProtobufList protobufList, ab abVar) {
        e2 e2Var = (e2) protobufList;
        int iR = r(bArr, i2, abVar);
        e2Var.c(abVar.int1);
        while (iR < i3) {
            int iR2 = r(bArr, iR, abVar);
            if (i != abVar.int1) {
                break;
            }
            iR = r(bArr, iR2, abVar);
            e2Var.c(abVar.int1);
        }
        return iR;
    }

    public static int t(byte[] bArr, int i, ab abVar) {
        int i2 = i + 1;
        long j = bArr[i];
        if (j >= 0) {
            abVar.long1 = j;
            return i2;
        }
        int i3 = i + 2;
        byte b = bArr[i2];
        long j2 = (j & 127) | (((long) (b & gi.MAX_VALUE)) << 7);
        int i4 = 7;
        while (b < 0) {
            int i5 = i3 + 1;
            byte b2 = bArr[i3];
            i4 += 7;
            j2 |= ((long) (b2 & gi.MAX_VALUE)) << i4;
            b = b2;
            i3 = i5;
        }
        abVar.long1 = j2;
        return i3;
    }

    public static int u(Object obj, br1 br1Var, byte[] bArr, int i, int i2, int i3, ab abVar) {
        t2 t2Var = (t2) br1Var;
        int i4 = abVar.recursionDepth + 1;
        abVar.recursionDepth = i4;
        if (i4 >= 100) {
            throw new InvalidProtocolBufferException("Protocol message had too many levels of nesting.  May be malicious.  Use setRecursionLimit() to increase the recursion depth limit.");
        }
        int iF = t2Var.F(obj, bArr, i, i2, i3, abVar);
        abVar.recursionDepth--;
        abVar.object1 = obj;
        return iF;
    }

    public static int v(Object obj, br1 br1Var, byte[] bArr, int i, int i2, ab abVar) {
        int iQ = i + 1;
        int i3 = bArr[i];
        if (i3 < 0) {
            iQ = q(i3, bArr, iQ, abVar);
            i3 = abVar.int1;
        }
        int i4 = iQ;
        if (i3 < 0 || i3 > i2 - i4) {
            throw InvalidProtocolBufferException.h();
        }
        int i5 = abVar.recursionDepth + 1;
        abVar.recursionDepth = i5;
        if (i5 >= 100) {
            throw new InvalidProtocolBufferException("Protocol message had too many levels of nesting.  May be malicious.  Use setRecursionLimit() to increase the recursion depth limit.");
        }
        int i6 = i4 + i3;
        br1Var.i(obj, bArr, i4, i6, abVar);
        abVar.recursionDepth--;
        abVar.object1 = obj;
        return i6;
    }

    public static int w(int i, byte[] bArr, int i2, int i3, ab abVar) {
        if (WireFormat.getTagFieldNumber(i) == 0) {
            throw InvalidProtocolBufferException.b();
        }
        int tagWireType = WireFormat.getTagWireType(i);
        if (tagWireType == 0) {
            return t(bArr, i2, abVar);
        }
        if (tagWireType == 1) {
            return i2 + 8;
        }
        if (tagWireType == 2) {
            return r(bArr, i2, abVar) + abVar.int1;
        }
        if (tagWireType != 3) {
            if (tagWireType == 5) {
                return i2 + 4;
            }
            throw InvalidProtocolBufferException.b();
        }
        int i4 = (i & (-8)) | 4;
        int i5 = 0;
        while (i2 < i3) {
            i2 = r(bArr, i2, abVar);
            i5 = abVar.int1;
            if (i5 == i4) {
                break;
            }
            i2 = w(i5, bArr, i2, i3, abVar);
        }
        if (i2 > i3 || i5 != i4) {
            throw InvalidProtocolBufferException.g();
        }
        return i2;
    }
}
