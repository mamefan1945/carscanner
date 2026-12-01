package com.google.crypto.tink.shaded.protobuf;

import androidx.constraintlayout.core.motion.utils.TypedValues;
import defpackage.kq0;
import defpackage.tm1;
import defpackage.um1;
import java.io.InputStream;
import java.io.OutputStream;
import java.nio.ByteBuffer;
import java.nio.charset.Charset;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c3 extends ByteString {
    public static final int[] i = {1, 1, 2, 3, 5, 8, 13, 21, 34, 55, 89, 144, 233, 377, TypedValues.MotionType.TYPE_QUANTIZE_MOTIONSTEPS, 987, 1597, 2584, 4181, 6765, 10946, 17711, 28657, 46368, 75025, 121393, 196418, 317811, 514229, 832040, 1346269, 2178309, 3524578, 5702887, 9227465, 14930352, 24157817, 39088169, 63245986, 102334155, 165580141, 267914296, 433494437, 701408733, 1134903170, 1836311903, Integer.MAX_VALUE};
    public final int d;
    public final ByteString e;
    public final ByteString f;
    public final int g;
    public final int h;

    public c3(ByteString byteString, ByteString byteString2) {
        this.e = byteString;
        this.f = byteString2;
        int size = byteString.size();
        this.g = size;
        this.d = byteString2.size() + size;
        this.h = Math.max(byteString.getTreeDepth(), byteString2.getTreeDepth()) + 1;
    }

    public static int k(int i2) {
        if (i2 >= 47) {
            return Integer.MAX_VALUE;
        }
        return i[i2];
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final ByteBuffer asReadOnlyByteBuffer() {
        return ByteBuffer.wrap(toByteArray()).asReadOnlyBuffer();
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final List asReadOnlyByteBufferList() {
        ArrayList arrayList = new ArrayList();
        ArrayDeque arrayDeque = new ArrayDeque(this.h);
        arrayDeque.push(this);
        ByteString byteString = this.e;
        while (byteString instanceof c3) {
            c3 c3Var = (c3) byteString;
            arrayDeque.push(c3Var);
            byteString = c3Var.e;
        }
        k kVar = (k) byteString;
        while (true) {
            if (!(kVar != null)) {
                return arrayList;
            }
            k kVar2 = null;
            if (kVar == null) {
                kq0.p();
                return null;
            }
            while (!arrayDeque.isEmpty()) {
                ByteString byteString2 = ((c3) arrayDeque.pop()).f;
                while (byteString2 instanceof c3) {
                    c3 c3Var2 = (c3) byteString2;
                    arrayDeque.push(c3Var2);
                    byteString2 = c3Var2.e;
                }
                k kVar3 = (k) byteString2;
                if (!kVar3.isEmpty()) {
                    kVar2 = kVar3;
                    break;
                }
            }
            arrayList.add(kVar.asReadOnlyByteBuffer());
            kVar = kVar2;
        }
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final byte byteAt(int i2) {
        ByteString.e(i2, this.d);
        return h(i2);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void copyTo(ByteBuffer byteBuffer) {
        this.e.copyTo(byteBuffer);
        this.f.copyTo(byteBuffer);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void copyToInternal(byte[] bArr, int i2, int i3, int i4) {
        int i5 = i2 + i4;
        ByteString byteString = this.e;
        int i6 = this.g;
        if (i5 <= i6) {
            byteString.copyToInternal(bArr, i2, i3, i4);
            return;
        }
        ByteString byteString2 = this.f;
        if (i2 >= i6) {
            byteString2.copyToInternal(bArr, i2 - i6, i3, i4);
            return;
        }
        int i7 = i6 - i2;
        byteString.copyToInternal(bArr, i2, i3, i7);
        byteString2.copyToInternal(bArr, 0, i3 + i7, i4 - i7);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final boolean equals(Object obj) {
        if (obj == this) {
            return true;
        }
        if (obj instanceof ByteString) {
            ByteString byteString = (ByteString) obj;
            int size = byteString.size();
            int i2 = this.d;
            if (i2 == size) {
                if (i2 == 0) {
                    return true;
                }
                int iPeekCachedHashCode = peekCachedHashCode();
                int iPeekCachedHashCode2 = byteString.peekCachedHashCode();
                if (iPeekCachedHashCode == 0 || iPeekCachedHashCode2 == 0 || iPeekCachedHashCode == iPeekCachedHashCode2) {
                    tm1 tm1Var = new tm1(this);
                    k kVarB = tm1Var.next();
                    tm1 tm1Var2 = new tm1(byteString);
                    k kVarB2 = tm1Var2.next();
                    int i3 = 0;
                    int i4 = 0;
                    int i5 = 0;
                    while (true) {
                        int size2 = kVarB.size() - i3;
                        int size3 = kVarB2.size() - i4;
                        int iMin = Math.min(size2, size3);
                        if (!(i3 == 0 ? kVarB.k(kVarB2, i4, iMin) : kVarB2.k(kVarB, i3, iMin))) {
                            break;
                        }
                        i5 += iMin;
                        if (i5 >= i2) {
                            if (i5 == i2) {
                                return true;
                            }
                            throw new IllegalStateException();
                        }
                        if (iMin == size2) {
                            kVarB = tm1Var.next();
                            i3 = 0;
                        } else {
                            i3 += iMin;
                        }
                        if (iMin == size3) {
                            kVarB2 = tm1Var2.next();
                            i4 = 0;
                        } else {
                            i4 += iMin;
                        }
                    }
                }
            }
        }
        return false;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final int getTreeDepth() {
        return this.h;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final byte h(int i2) {
        int i3 = this.g;
        return i2 < i3 ? this.e.h(i2) : this.f.h(i2 - i3);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final boolean isBalanced() {
        return this.d >= k(this.h);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final boolean isValidUtf8() {
        int iPartialIsValidUtf8 = this.e.partialIsValidUtf8(0, 0, this.g);
        ByteString byteString = this.f;
        return byteString.partialIsValidUtf8(iPartialIsValidUtf8, 0, byteString.size()) == 0;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString, java.lang.Iterable
    /* JADX INFO: renamed from: iterator */
    public final Iterator<Byte> iterator2() {
        return new b3(this);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void j(OutputStream outputStream, int i2, int i3) {
        int i4 = i2 + i3;
        ByteString byteString = this.e;
        int i5 = this.g;
        if (i4 <= i5) {
            byteString.j(outputStream, i2, i3);
            return;
        }
        ByteString byteString2 = this.f;
        if (i2 >= i5) {
            byteString2.j(outputStream, i2 - i5, i3);
            return;
        }
        int i6 = i5 - i2;
        byteString.j(outputStream, i2, i6);
        byteString2.j(outputStream, 0, i3 - i6);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final CodedInputStream newCodedInput() {
        return CodedInputStream.newInstance((Iterable<ByteBuffer>) asReadOnlyByteBufferList(), true);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final InputStream newInput() {
        return new um1(this);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final int partialHash(int i2, int i3, int i4) {
        int i5 = i3 + i4;
        ByteString byteString = this.e;
        int i6 = this.g;
        if (i5 <= i6) {
            return byteString.partialHash(i2, i3, i4);
        }
        ByteString byteString2 = this.f;
        if (i3 >= i6) {
            return byteString2.partialHash(i2, i3 - i6, i4);
        }
        int i7 = i6 - i3;
        return byteString2.partialHash(byteString.partialHash(i2, i3, i7), 0, i4 - i7);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final int partialIsValidUtf8(int i2, int i3, int i4) {
        int i5 = i3 + i4;
        ByteString byteString = this.e;
        int i6 = this.g;
        if (i5 <= i6) {
            return byteString.partialIsValidUtf8(i2, i3, i4);
        }
        ByteString byteString2 = this.f;
        if (i3 >= i6) {
            return byteString2.partialIsValidUtf8(i2, i3 - i6, i4);
        }
        int i7 = i6 - i3;
        return byteString2.partialIsValidUtf8(byteString.partialIsValidUtf8(i2, i3, i7), 0, i4 - i7);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final int size() {
        return this.d;
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final ByteString substring(int i2, int i3) {
        int i4 = this.d;
        int iF = ByteString.f(i2, i3, i4);
        if (iF == 0) {
            return ByteString.EMPTY;
        }
        if (iF == i4) {
            return this;
        }
        ByteString byteString = this.e;
        int i5 = this.g;
        if (i3 <= i5) {
            return byteString.substring(i2, i3);
        }
        ByteString byteString2 = this.f;
        return i2 >= i5 ? byteString2.substring(i2 - i5, i3 - i5) : new c3(byteString.substring(i2), byteString2.substring(0, i3 - i5));
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final String toStringInternal(Charset charset) {
        return new String(toByteArray(), charset);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void writeTo(OutputStream outputStream) {
        this.e.writeTo(outputStream);
        this.f.writeTo(outputStream);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString, java.lang.Iterable
    /* JADX INFO: renamed from: iterator, reason: avoid collision after fix types in other method */
    public final Iterator<Byte> iterator2() {
        return new b3(this);
    }

    @Override // com.google.crypto.tink.shaded.protobuf.ByteString
    public final void writeTo(ByteOutput byteOutput) {
        this.e.writeTo(byteOutput);
        this.f.writeTo(byteOutput);
    }
}
