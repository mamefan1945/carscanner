package com.google.crypto.tink.shaded.protobuf;

import defpackage.e03;
import defpackage.ii;
import defpackage.ji;
import defpackage.jj1;
import defpackage.ki;
import defpackage.kz;
import defpackage.m6;
import defpackage.mi;
import defpackage.qc;
import defpackage.rc;
import defpackage.v20;
import java.io.IOException;
import java.io.InputStream;
import java.io.OutputStream;
import java.io.Serializable;
import java.io.UnsupportedEncodingException;
import java.nio.ByteBuffer;
import java.nio.charset.Charset;
import java.nio.charset.UnsupportedCharsetException;
import java.util.ArrayDeque;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collection;
import java.util.Comparator;
import java.util.Iterator;
import java.util.List;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ByteString implements Iterable<Byte>, Serializable {
    public static final ByteString EMPTY = new ki(Internal.EMPTY_BYTE_ARRAY);
    public static final ji b;
    public static final i c;
    public int a = 0;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface ByteIterator extends Iterator<Byte> {
        byte a();
    }

    static {
        b = m6.a() ? new rc((byte) 2) : new qc((byte) 2);
        c = new i();
    }

    public static ByteString copyFrom(Iterable<ByteString> iterable) {
        int size;
        if (iterable instanceof Collection) {
            size = ((Collection) iterable).size();
        } else {
            Iterator<ByteString> it = iterable.iterator();
            size = 0;
            while (it.hasNext()) {
                it.next();
                size++;
            }
        }
        return size == 0 ? EMPTY : d(iterable.iterator(), size);
    }

    public static ByteString copyFromUtf8(String str) {
        return new ki(str.getBytes(Internal.a));
    }

    public static ByteString d(Iterator it, int i) {
        if (i < 1) {
            jj1.h(defpackage.b2.k(i, "length (", ") must be >= 1"));
            return null;
        }
        if (i == 1) {
            return (ByteString) it.next();
        }
        int i2 = i >>> 1;
        return d(it, i2).concat(d(it, i - i2));
    }

    public static void e(int i, int i2) {
        if (((i2 - (i + 1)) | i) < 0) {
            if (i >= 0) {
                throw new ArrayIndexOutOfBoundsException(defpackage.b2.l(i, "Index > length: ", ", ", i2));
            }
            throw new ArrayIndexOutOfBoundsException(defpackage.b2.j(i, "Index < 0: "));
        }
    }

    public static final ByteString empty() {
        return EMPTY;
    }

    public static int f(int i, int i2, int i3) {
        int i4 = i2 - i;
        if ((i | i2 | i4 | (i3 - i2)) >= 0) {
            return i4;
        }
        if (i < 0) {
            v20.h(defpackage.b2.k(i, "Beginning index: ", " < 0"));
            return 0;
        }
        if (i2 < i) {
            v20.h(defpackage.b2.l(i, "Beginning index larger than ending index: ", ", ", i2));
            return 0;
        }
        v20.h(defpackage.b2.l(i2, "End index: ", " >= ", i3));
        return 0;
    }

    public static ByteString fromHex(String str) {
        if (str.length() % 2 != 0) {
            StringBuilder sbV = defpackage.b2.v("Invalid hexString ", str, " of length ");
            sbV.append(str.length());
            sbV.append(" must be even.");
            throw new NumberFormatException(sbV.toString());
        }
        int length = str.length() / 2;
        byte[] bArr = new byte[length];
        for (int i = 0; i < length; i++) {
            int i2 = i * 2;
            bArr[i] = (byte) (g(i2 + 1, str) | (g(i2, str) << 4));
        }
        return new ki(bArr);
    }

    public static int g(int i, String str) {
        int i2;
        char cCharAt = str.charAt(i);
        if (cCharAt >= '0' && cCharAt <= '9') {
            i2 = cCharAt - '0';
        } else if (cCharAt < 'A' || cCharAt > 'F') {
            i2 = (cCharAt < 'a' || cCharAt > 'f') ? -1 : cCharAt - 'W';
        } else {
            i2 = cCharAt - '7';
        }
        if (i2 != -1) {
            return i2;
        }
        StringBuilder sbV = defpackage.b2.v("Invalid hexString ", str, " must only contain [0-9a-fA-F] but contained ");
        sbV.append(str.charAt(i));
        sbV.append(" at index ");
        sbV.append(i);
        throw new NumberFormatException(sbV.toString());
    }

    public static k i(ByteBuffer byteBuffer) {
        if (!byteBuffer.hasArray()) {
            return new mi(byteBuffer);
        }
        return new ii(byteBuffer.array(), byteBuffer.position() + byteBuffer.arrayOffset(), byteBuffer.remaining());
    }

    public static Output newOutput() {
        return new Output(128);
    }

    public static ByteString readFrom(InputStream inputStream, int i, int i2) throws IOException {
        ArrayList arrayList = new ArrayList();
        while (true) {
            byte[] bArr = new byte[i];
            int i3 = 0;
            while (i3 < i) {
                int i4 = inputStream.read(bArr, i3, i - i3);
                if (i4 == -1) {
                    break;
                }
                i3 += i4;
            }
            ByteString byteStringCopyFrom = i3 == 0 ? null : copyFrom(bArr, 0, i3);
            if (byteStringCopyFrom == null) {
                return copyFrom(arrayList);
            }
            arrayList.add(byteStringCopyFrom);
            i = Math.min(i * 2, i2);
        }
    }

    public static Comparator<ByteString> unsignedLexicographicalComparator() {
        return c;
    }

    public abstract ByteBuffer asReadOnlyByteBuffer();

    public abstract List<ByteBuffer> asReadOnlyByteBufferList();

    public abstract byte byteAt(int i);

    public final ByteString concat(ByteString byteString) {
        if (Integer.MAX_VALUE - size() < byteString.size()) {
            throw new IllegalArgumentException("ByteString would be too long: " + size() + "+" + byteString.size());
        }
        if (byteString.size() == 0) {
            return this;
        }
        if (size() == 0) {
            return byteString;
        }
        int size = byteString.size() + size();
        if (size < 128) {
            int size2 = size();
            int size3 = byteString.size();
            byte[] bArr = new byte[size2 + size3];
            copyTo(bArr, 0, 0, size2);
            byteString.copyTo(bArr, 0, size2, size3);
            return new ki(bArr);
        }
        if (this instanceof c3) {
            c3 c3Var = (c3) this;
            ByteString byteString2 = c3Var.f;
            int size4 = byteString.size() + byteString2.size();
            ByteString byteString3 = c3Var.e;
            if (size4 < 128) {
                int size5 = byteString2.size();
                int size6 = byteString.size();
                byte[] bArr2 = new byte[size5 + size6];
                byteString2.copyTo(bArr2, 0, 0, size5);
                byteString.copyTo(bArr2, 0, size5, size6);
                return new c3(byteString3, new ki(bArr2));
            }
            if (byteString3.getTreeDepth() > byteString2.getTreeDepth() && c3Var.h > byteString.getTreeDepth()) {
                return new c3(byteString3, new c3(byteString2, byteString));
            }
        }
        if (size >= c3.k(Math.max(getTreeDepth(), byteString.getTreeDepth()) + 1)) {
            return new c3(this, byteString);
        }
        kz kzVar = new kz((byte) 1);
        kzVar.a(this);
        kzVar.a(byteString);
        ArrayDeque arrayDeque = kzVar.a;
        ByteString c3Var2 = (ByteString) arrayDeque.pop();
        while (!arrayDeque.isEmpty()) {
            c3Var2 = new c3((ByteString) arrayDeque.pop(), c3Var2);
        }
        return c3Var2;
    }

    public abstract void copyTo(ByteBuffer byteBuffer);

    @Deprecated
    public final void copyTo(byte[] bArr, int i, int i2, int i3) {
        f(i, i + i3, size());
        f(i2, i2 + i3, bArr.length);
        if (i3 > 0) {
            copyToInternal(bArr, i, i2, i3);
        }
    }

    public abstract void copyToInternal(byte[] bArr, int i, int i2, int i3);

    public final boolean endsWith(ByteString byteString) {
        return size() >= byteString.size() && substring(size() - byteString.size()).equals(byteString);
    }

    public abstract boolean equals(Object obj);

    public abstract int getTreeDepth();

    public abstract byte h(int i);

    public final int hashCode() {
        int iPartialHash = this.a;
        if (iPartialHash == 0) {
            int size = size();
            iPartialHash = partialHash(size, 0, size);
            if (iPartialHash == 0) {
                iPartialHash = 1;
            }
            this.a = iPartialHash;
        }
        return iPartialHash;
    }

    public abstract boolean isBalanced();

    public final boolean isEmpty() {
        return size() == 0;
    }

    public abstract boolean isValidUtf8();

    @Override // java.lang.Iterable
    /* JADX INFO: renamed from: iterator, reason: merged with bridge method [inline-methods] */
    public Iterator<Byte> iterator2() {
        return new h(this);
    }

    public abstract void j(OutputStream outputStream, int i, int i2);

    public abstract CodedInputStream newCodedInput();

    public abstract InputStream newInput();

    public abstract int partialHash(int i, int i2, int i3);

    public abstract int partialIsValidUtf8(int i, int i2, int i3);

    public final int peekCachedHashCode() {
        return this.a;
    }

    public abstract int size();

    public final boolean startsWith(ByteString byteString) {
        return size() >= byteString.size() && substring(0, byteString.size()).equals(byteString);
    }

    public final ByteString substring(int i) {
        return substring(i, size());
    }

    public abstract ByteString substring(int i, int i2);

    public final byte[] toByteArray() {
        int size = size();
        if (size == 0) {
            return Internal.EMPTY_BYTE_ARRAY;
        }
        byte[] bArr = new byte[size];
        copyToInternal(bArr, 0, 0, size);
        return bArr;
    }

    public final String toString() {
        Locale locale = Locale.ROOT;
        String hexString = Integer.toHexString(System.identityHashCode(this));
        int size = size();
        String strM = size() <= 50 ? e03.m(this) : e03.m(substring(0, 47)).concat("...");
        StringBuilder sb = new StringBuilder("<ByteString@");
        sb.append(hexString);
        sb.append(" size=");
        sb.append(size);
        sb.append(" contents=\"");
        return defpackage.b2.s(sb, strM, "\">");
    }

    public abstract String toStringInternal(Charset charset);

    public final String toStringUtf8() {
        return toString(Internal.a);
    }

    public abstract void writeTo(ByteOutput byteOutput);

    public abstract void writeTo(OutputStream outputStream);

    public final void writeTo(OutputStream outputStream, int i, int i2) {
        f(i, i + i2, size());
        if (i2 > 0) {
            j(outputStream, i, i2);
        }
    }

    public static Output newOutput(int i) {
        return new Output(i);
    }

    public void copyTo(byte[] bArr, int i) {
        copyTo(bArr, 0, i, size());
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Output extends OutputStream {
        public static final byte[] f = new byte[0];
        public final int a;
        public final ArrayList b;
        public int c;
        public byte[] d;
        public int e;

        public Output(int i) {
            if (i < 0) {
                jj1.h("Buffer size < 0");
                throw null;
            }
            this.a = i;
            this.b = new ArrayList();
            this.d = new byte[i];
        }

        public final void a(int i) {
            this.b.add(new ki(this.d));
            int length = this.c + this.d.length;
            this.c = length;
            this.d = new byte[Math.max(this.a, Math.max(i, length >>> 1))];
            this.e = 0;
        }

        public final void c() {
            int i = this.e;
            byte[] bArr = this.d;
            int length = bArr.length;
            ArrayList arrayList = this.b;
            if (i >= length) {
                arrayList.add(new ki(this.d));
                this.d = f;
            } else if (i > 0) {
                arrayList.add(new ki(Arrays.copyOf(bArr, i)));
            }
            this.c += this.e;
            this.e = 0;
        }

        public synchronized void reset() {
            this.b.clear();
            this.c = 0;
            this.e = 0;
        }

        public synchronized int size() {
            return this.c + this.e;
        }

        public synchronized ByteString toByteString() {
            c();
            return ByteString.copyFrom(this.b);
        }

        public final String toString() {
            return String.format("<ByteString.Output@%s size=%d>", Integer.toHexString(System.identityHashCode(this)), Integer.valueOf(size()));
        }

        @Override // java.io.OutputStream
        public synchronized void write(byte[] bArr, int i, int i2) {
            try {
                byte[] bArr2 = this.d;
                int length = bArr2.length;
                int i3 = this.e;
                if (i2 <= length - i3) {
                    System.arraycopy(bArr, i, bArr2, i3, i2);
                    this.e += i2;
                } else {
                    int length2 = bArr2.length - i3;
                    System.arraycopy(bArr, i, bArr2, i3, length2);
                    int i4 = i2 - length2;
                    a(i4);
                    System.arraycopy(bArr, i + length2, this.d, 0, i4);
                    this.e = i4;
                }
            } catch (Throwable th) {
                throw th;
            }
        }

        public void writeTo(OutputStream outputStream) throws IOException {
            int i;
            ByteString[] byteStringArr;
            byte[] bArr;
            int i2;
            synchronized (this) {
                byteStringArr = (ByteString[]) this.b.toArray(new ByteString[0]);
                bArr = this.d;
                i2 = this.e;
            }
            for (ByteString byteString : byteStringArr) {
                byteString.writeTo(outputStream);
            }
            outputStream.write(Arrays.copyOf(bArr, i2));
        }

        @Override // java.io.OutputStream
        public synchronized void write(int i) {
            try {
                if (this.e == this.d.length) {
                    a(1);
                }
                byte[] bArr = this.d;
                int i2 = this.e;
                this.e = i2 + 1;
                bArr[i2] = (byte) i;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public static ByteString copyFrom(byte[] bArr) {
        return copyFrom(bArr, 0, bArr.length);
    }

    public static ByteString copyFrom(ByteBuffer byteBuffer, int i) {
        f(0, i, byteBuffer.remaining());
        byte[] bArr = new byte[i];
        byteBuffer.get(bArr);
        return new ki(bArr);
    }

    public static ByteString copyFrom(ByteBuffer byteBuffer) {
        return copyFrom(byteBuffer, byteBuffer.remaining());
    }

    public static ByteString copyFrom(String str, String str2) {
        return new ki(str.getBytes(str2));
    }

    public static ByteString readFrom(InputStream inputStream, int i) {
        return readFrom(inputStream, i, i);
    }

    public static ByteString copyFrom(String str, Charset charset) {
        return new ki(str.getBytes(charset));
    }

    public static ByteString readFrom(InputStream inputStream) {
        return readFrom(inputStream, 256, 8192);
    }

    public static ByteString copyFrom(byte[] bArr, int i, int i2) {
        f(i, i + i2, bArr.length);
        return new ki(b.c(i, i2, bArr));
    }

    public final String toString(Charset charset) {
        return size() == 0 ? "" : toStringInternal(charset);
    }

    public final String toString(String str) throws UnsupportedEncodingException {
        try {
            return toString(Charset.forName(str));
        } catch (UnsupportedCharsetException e) {
            UnsupportedEncodingException unsupportedEncodingException = new UnsupportedEncodingException(str);
            unsupportedEncodingException.initCause(e);
            throw unsupportedEncodingException;
        }
    }
}
