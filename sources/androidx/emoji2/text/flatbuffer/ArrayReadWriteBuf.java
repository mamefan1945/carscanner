package androidx.emoji2.text.flatbuffer;

import defpackage.aj1;
import defpackage.p11;
import defpackage.r72;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ArrayReadWriteBuf implements aj1 {
    public byte[] a;
    public int b;

    public ArrayReadWriteBuf(byte[] bArr) {
        this.a = bArr;
        this.b = 0;
    }

    @Override // defpackage.zi1
    public byte[] data() {
        return this.a;
    }

    @Override // defpackage.zi1
    public byte get(int i) {
        return this.a[i];
    }

    public boolean getBoolean(int i) {
        return this.a[i] != 0;
    }

    @Override // defpackage.zi1
    public double getDouble(int i) {
        return Double.longBitsToDouble(getLong(i));
    }

    @Override // defpackage.zi1
    public float getFloat(int i) {
        return Float.intBitsToFloat(getInt(i));
    }

    @Override // defpackage.zi1
    public int getInt(int i) {
        byte[] bArr = this.a;
        return (bArr[i] & r72.MAX_VALUE) | (bArr[i + 3] << 24) | ((bArr[i + 2] & r72.MAX_VALUE) << 16) | ((bArr[i + 1] & r72.MAX_VALUE) << 8);
    }

    @Override // defpackage.zi1
    public long getLong(int i) {
        byte[] bArr = this.a;
        long j = (((long) bArr[i]) & 255) | ((((long) bArr[i + 1]) & 255) << 8) | ((((long) bArr[i + 2]) & 255) << 16) | ((((long) bArr[i + 3]) & 255) << 24) | ((((long) bArr[i + 4]) & 255) << 32) | ((((long) bArr[i + 5]) & 255) << 40);
        return (((long) bArr[i + 7]) << 56) | j | ((255 & ((long) bArr[i + 6])) << 48);
    }

    @Override // defpackage.zi1
    public short getShort(int i) {
        byte[] bArr = this.a;
        return (short) ((bArr[i] & r72.MAX_VALUE) | (bArr[i + 1] << 8));
    }

    @Override // defpackage.zi1
    public String getString(int i, int i2) {
        return Utf8Safe.decodeUtf8Array(this.a, i, i2);
    }

    @Override // defpackage.zi1
    public int limit() {
        return this.b;
    }

    @Override // defpackage.aj1
    public void put(byte b) {
        set(this.b, b);
        this.b++;
    }

    public void putBoolean(boolean z) {
        setBoolean(this.b, z);
        this.b++;
    }

    @Override // defpackage.aj1
    public void putDouble(double d) {
        setDouble(this.b, d);
        this.b += 8;
    }

    @Override // defpackage.aj1
    public void putFloat(float f) {
        setFloat(this.b, f);
        this.b += 4;
    }

    @Override // defpackage.aj1
    public void putInt(int i) {
        setInt(this.b, i);
        this.b += 4;
    }

    @Override // defpackage.aj1
    public void putLong(long j) {
        setLong(this.b, j);
        this.b += 8;
    }

    @Override // defpackage.aj1
    public void putShort(short s) {
        setShort(this.b, s);
        this.b += 2;
    }

    public boolean requestCapacity(int i) {
        byte[] bArr = this.a;
        if (bArr.length > i) {
            return true;
        }
        int length = bArr.length;
        this.a = Arrays.copyOf(bArr, length + (length >> 1));
        return true;
    }

    public void set(int i, byte[] bArr, int i2, int i3) {
        requestCapacity((i3 - i2) + i);
        System.arraycopy(bArr, i2, this.a, i, i3);
    }

    public void setBoolean(int i, boolean z) {
        set(i, z ? (byte) 1 : (byte) 0);
    }

    public void setDouble(int i, double d) {
        requestCapacity(i + 8);
        long jDoubleToRawLongBits = Double.doubleToRawLongBits(d);
        int i2 = (int) jDoubleToRawLongBits;
        byte[] bArr = this.a;
        bArr[i] = (byte) (i2 & p11.ACTION_MASK);
        bArr[i + 1] = (byte) ((i2 >> 8) & p11.ACTION_MASK);
        bArr[i + 2] = (byte) ((i2 >> 16) & p11.ACTION_MASK);
        bArr[i + 3] = (byte) ((i2 >> 24) & p11.ACTION_MASK);
        int i3 = (int) (jDoubleToRawLongBits >> 32);
        bArr[i + 4] = (byte) (i3 & p11.ACTION_MASK);
        bArr[i + 5] = (byte) ((i3 >> 8) & p11.ACTION_MASK);
        bArr[i + 6] = (byte) ((i3 >> 16) & p11.ACTION_MASK);
        bArr[i + 7] = (byte) ((i3 >> 24) & p11.ACTION_MASK);
    }

    public void setFloat(int i, float f) {
        requestCapacity(i + 4);
        int iFloatToRawIntBits = Float.floatToRawIntBits(f);
        byte[] bArr = this.a;
        bArr[i] = (byte) (iFloatToRawIntBits & p11.ACTION_MASK);
        bArr[i + 1] = (byte) ((iFloatToRawIntBits >> 8) & p11.ACTION_MASK);
        bArr[i + 2] = (byte) ((iFloatToRawIntBits >> 16) & p11.ACTION_MASK);
        bArr[i + 3] = (byte) ((iFloatToRawIntBits >> 24) & p11.ACTION_MASK);
    }

    public void setInt(int i, int i2) {
        requestCapacity(i + 4);
        byte[] bArr = this.a;
        bArr[i] = (byte) (i2 & p11.ACTION_MASK);
        bArr[i + 1] = (byte) ((i2 >> 8) & p11.ACTION_MASK);
        bArr[i + 2] = (byte) ((i2 >> 16) & p11.ACTION_MASK);
        bArr[i + 3] = (byte) ((i2 >> 24) & p11.ACTION_MASK);
    }

    public void setLong(int i, long j) {
        requestCapacity(i + 8);
        int i2 = (int) j;
        byte[] bArr = this.a;
        bArr[i] = (byte) (i2 & p11.ACTION_MASK);
        bArr[i + 1] = (byte) ((i2 >> 8) & p11.ACTION_MASK);
        bArr[i + 2] = (byte) ((i2 >> 16) & p11.ACTION_MASK);
        bArr[i + 3] = (byte) ((i2 >> 24) & p11.ACTION_MASK);
        int i3 = (int) (j >> 32);
        bArr[i + 4] = (byte) (i3 & p11.ACTION_MASK);
        bArr[i + 5] = (byte) ((i3 >> 8) & p11.ACTION_MASK);
        bArr[i + 6] = (byte) ((i3 >> 16) & p11.ACTION_MASK);
        bArr[i + 7] = (byte) ((i3 >> 24) & p11.ACTION_MASK);
    }

    public void setShort(int i, short s) {
        requestCapacity(i + 2);
        byte[] bArr = this.a;
        bArr[i] = (byte) (s & 255);
        bArr[i + 1] = (byte) ((s >> 8) & p11.ACTION_MASK);
    }

    @Override // defpackage.aj1
    public int writePosition() {
        return this.b;
    }

    public ArrayReadWriteBuf(int i) {
        this(new byte[i]);
    }

    public ArrayReadWriteBuf() {
        this(10);
    }

    public ArrayReadWriteBuf(byte[] bArr, int i) {
        this.a = bArr;
        this.b = i;
    }

    @Override // defpackage.aj1
    public void put(byte[] bArr, int i, int i2) {
        set(this.b, bArr, i, i2);
        this.b += i2;
    }

    public void set(int i, byte b) {
        requestCapacity(i + 1);
        this.a[i] = b;
    }
}
