package androidx.emoji2.text.flatbuffer;

import defpackage.aj1;
import defpackage.hv1;
import defpackage.r90;
import defpackage.s90;
import java.math.BigInteger;
import java.nio.ByteBuffer;
import java.nio.charset.StandardCharsets;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class FlexBuffersBuilder {
    public static final int BUILDER_FLAG_NONE = 0;
    public static final int BUILDER_FLAG_SHARE_ALL = 7;
    public static final int BUILDER_FLAG_SHARE_KEYS = 1;
    public static final int BUILDER_FLAG_SHARE_KEYS_AND_STRINGS = 3;
    public static final int BUILDER_FLAG_SHARE_KEY_VECTORS = 4;
    public static final int BUILDER_FLAG_SHARE_STRINGS = 2;
    public final aj1 a;
    public final ArrayList b;
    public final HashMap c;
    public final HashMap d;
    public final int e;
    public final r90 f;

    public FlexBuffersBuilder(aj1 aj1Var, int i) {
        this.b = new ArrayList();
        this.c = new HashMap();
        this.d = new HashMap();
        this.f = new r90(this, (byte) 0);
        this.a = aj1Var;
        this.e = i;
    }

    public static int d(long j) {
        if (j <= 255) {
            return 0;
        }
        if (j <= 65535) {
            return 1;
        }
        return j <= 4294967295L ? 2 : 3;
    }

    private void putUInt(String str, long j) {
        s90 s90Var;
        int iC = c(str);
        int iD = d(j);
        if (iD == 0) {
            s90Var = new s90(iC, 2, 0, (int) j);
        } else if (iD == 1) {
            s90Var = new s90(iC, 2, 1, (int) j);
        } else {
            s90Var = iD == 2 ? new s90(iC, 2, 2, (int) j) : new s90(iC, 2, 3, j);
        }
        this.b.add(s90Var);
    }

    private void putUInt64(String str, long j) {
        this.b.add(new s90(c(str), 2, 3, j));
    }

    public final int a(int i) {
        int i2 = 1 << i;
        aj1 aj1Var = this.a;
        int i3 = (i2 - 1) & ((~aj1Var.writePosition()) + 1);
        while (true) {
            int i4 = i3 - 1;
            if (i3 == 0) {
                return i2;
            }
            aj1Var.put((byte) 0);
            i3 = i4;
        }
    }

    public final s90 b(int i, int i2, int i3, boolean z, boolean z2, s90 s90Var) {
        int i4;
        int iE;
        int i5 = i3;
        long j = i5;
        int iMax = Math.max(0, d(j));
        aj1 aj1Var = this.a;
        if (s90Var != null) {
            iMax = Math.max(iMax, s90.a(s90Var.a, s90Var.b, s90Var.d, aj1Var.writePosition(), 0));
            i4 = 3;
        } else {
            i4 = 1;
        }
        int i6 = i2;
        int i7 = 4;
        while (true) {
            ArrayList arrayList = this.b;
            if (i6 >= arrayList.size()) {
                int i8 = i2;
                int iA = a(iMax);
                if (s90Var != null) {
                    g(iA, (int) (((long) aj1Var.writePosition()) - s90Var.d));
                    g(iA, 1 << s90Var.b);
                }
                if (!z2) {
                    g(iA, j);
                }
                int iWritePosition = aj1Var.writePosition();
                for (int i9 = i8; i9 < arrayList.size(); i9++) {
                    e((s90) arrayList.get(i9), iA);
                }
                if (!z) {
                    while (i8 < arrayList.size()) {
                        s90 s90Var2 = (s90) arrayList.get(i8);
                        int i10 = s90Var2.a;
                        int i11 = FlexBuffers.FBT_NULL;
                        boolean z3 = i10 <= 3 || i10 == 26;
                        int iMax2 = s90Var2.b;
                        if (z3) {
                            iMax2 = Math.max(iMax2, iMax);
                        }
                        aj1Var.put((byte) (iMax2 | (i10 << 2)));
                        i8++;
                    }
                }
                if (s90Var != null) {
                    iE = 9;
                } else if (z) {
                    if (!z2) {
                        i5 = 0;
                    }
                    iE = FlexBuffers.e(i7, i5);
                } else {
                    iE = 10;
                }
                return new s90(i, iE, iMax, iWritePosition);
            }
            s90 s90Var3 = (s90) arrayList.get(i6);
            iMax = Math.max(iMax, s90.a(s90Var3.a, s90Var3.b, s90Var3.d, aj1Var.writePosition(), i6 + i4));
            if (z && i6 == i2) {
                i7 = ((s90) arrayList.get(i6)).a;
                if ((i7 < 1 || i7 > 4) && i7 != 26) {
                    throw new FlexBuffers.FlexBufferException("TypedVector does not support this element type");
                }
            }
            i6++;
        }
    }

    public final int c(String str) {
        if (str == null) {
            return -1;
        }
        aj1 aj1Var = this.a;
        int iWritePosition = aj1Var.writePosition();
        int i = this.e & 1;
        HashMap map = this.c;
        if (i == 0) {
            byte[] bytes = str.getBytes(StandardCharsets.UTF_8);
            aj1Var.put(bytes, 0, bytes.length);
            aj1Var.put((byte) 0);
            map.put(str, Integer.valueOf(iWritePosition));
            return iWritePosition;
        }
        Integer num = (Integer) map.get(str);
        if (num != null) {
            return num.intValue();
        }
        byte[] bytes2 = str.getBytes(StandardCharsets.UTF_8);
        aj1Var.put(bytes2, 0, bytes2.length);
        aj1Var.put((byte) 0);
        map.put(str, Integer.valueOf(iWritePosition));
        return iWritePosition;
    }

    public final void e(s90 s90Var, int i) {
        int i2 = s90Var.a;
        long j = s90Var.d;
        if (i2 != 0 && i2 != 1 && i2 != 2) {
            aj1 aj1Var = this.a;
            if (i2 == 3) {
                double d = s90Var.c;
                if (i == 4) {
                    aj1Var.putFloat((float) d);
                    return;
                } else {
                    if (i == 8) {
                        aj1Var.putDouble(d);
                        return;
                    }
                    return;
                }
            }
            if (i2 != 26) {
                g(i, (int) (((long) aj1Var.writePosition()) - j));
                return;
            }
        }
        g(i, j);
    }

    public int endMap(String str, int i) {
        aj1 aj1Var;
        int iC = c(str);
        ArrayList arrayList = this.b;
        Collections.sort(arrayList.subList(i, arrayList.size()), this.f);
        long size = arrayList.size() - i;
        int iMax = Math.max(0, d(size));
        int i2 = i;
        while (true) {
            int size2 = arrayList.size();
            aj1Var = this.a;
            if (i2 >= size2) {
                break;
            }
            int i3 = i2 + 1;
            iMax = Math.max(iMax, s90.a(4, 0, ((s90) arrayList.get(i2)).e, aj1Var.writePosition(), i3));
            i2 = i3;
        }
        int iA = a(iMax);
        g(iA, size);
        int iWritePosition = aj1Var.writePosition();
        for (int i4 = i; i4 < arrayList.size(); i4++) {
            int i5 = ((s90) arrayList.get(i4)).e;
            g(iA, (int) (((long) aj1Var.writePosition()) - ((long) ((s90) arrayList.get(i4)).e)));
        }
        s90 s90VarB = b(iC, i, arrayList.size() - i, false, false, new s90(-1, FlexBuffers.e(4, 0), iMax, iWritePosition));
        while (arrayList.size() > i) {
            arrayList.remove(arrayList.size() - 1);
        }
        arrayList.add(s90VarB);
        return (int) s90VarB.d;
    }

    public int endVector(String str, int i, boolean z, boolean z2) {
        int iC = c(str);
        ArrayList arrayList = this.b;
        s90 s90VarB = b(iC, i, arrayList.size() - i, z, z2, null);
        while (arrayList.size() > i) {
            arrayList.remove(arrayList.size() - 1);
        }
        arrayList.add(s90VarB);
        return (int) s90VarB.d;
    }

    public final s90 f(byte[] bArr, int i, int i2, boolean z) {
        int iD = d(bArr.length);
        g(a(iD), bArr.length);
        aj1 aj1Var = this.a;
        int iWritePosition = aj1Var.writePosition();
        aj1Var.put(bArr, 0, bArr.length);
        if (z) {
            aj1Var.put((byte) 0);
        }
        return new s90(i, i2, iD, iWritePosition);
    }

    public ByteBuffer finish() {
        ArrayList arrayList = this.b;
        s90 s90Var = (s90) arrayList.get(0);
        aj1 aj1Var = this.a;
        int iA = a(s90.a(s90Var.a, s90Var.b, s90Var.d, aj1Var.writePosition(), 0));
        e((s90) arrayList.get(0), iA);
        s90 s90Var2 = (s90) arrayList.get(0);
        int i = s90Var2.a;
        int i2 = FlexBuffers.FBT_NULL;
        boolean z = i <= 3 || i == 26;
        int iMax = s90Var2.b;
        if (z) {
            iMax = Math.max(iMax, 0);
        }
        aj1Var.put((byte) (iMax | (i << 2)));
        aj1Var.put((byte) iA);
        return ByteBuffer.wrap(aj1Var.data(), 0, aj1Var.writePosition());
    }

    public final void g(int i, long j) {
        aj1 aj1Var = this.a;
        if (i == 1) {
            aj1Var.put((byte) j);
            return;
        }
        if (i == 2) {
            aj1Var.putShort((short) j);
        } else if (i == 4) {
            aj1Var.putInt((int) j);
        } else {
            if (i != 8) {
                return;
            }
            aj1Var.putLong(j);
        }
    }

    public aj1 getBuffer() {
        return this.a;
    }

    public int putBlob(String str, byte[] bArr) {
        s90 s90VarF = f(bArr, c(str), 25, false);
        this.b.add(s90VarF);
        return (int) s90VarF.d;
    }

    public void putBoolean(String str, boolean z) {
        this.b.add(new s90(c(str), 26, 0, z ? 1L : 0L));
    }

    public void putFloat(String str, float f) {
        this.b.add(new s90(c(str), 2, f));
    }

    public void putInt(String str, long j) {
        int iC = c(str);
        ArrayList arrayList = this.b;
        if (-128 <= j && j <= 127) {
            arrayList.add(new s90(iC, 1, 0, (int) j));
            return;
        }
        if (-32768 <= j && j <= 32767) {
            arrayList.add(new s90(iC, 1, 1, (int) j));
        } else if (hv1.NodeMetaAndPreviousMask > j || j > hv1.NodeLinkMask) {
            arrayList.add(new s90(iC, 1, 3, j));
        } else {
            arrayList.add(new s90(iC, 1, 2, (int) j));
        }
    }

    public int putString(String str, String str2) {
        int iC = c(str);
        int i = this.e & 2;
        ArrayList arrayList = this.b;
        if (i == 0) {
            s90 s90VarF = f(str2.getBytes(StandardCharsets.UTF_8), iC, 5, true);
            arrayList.add(s90VarF);
            return (int) s90VarF.d;
        }
        HashMap map = this.d;
        Integer num = (Integer) map.get(str2);
        if (num != null) {
            arrayList.add(new s90(iC, 5, d(str2.length()), num.intValue()));
            return num.intValue();
        }
        s90 s90VarF2 = f(str2.getBytes(StandardCharsets.UTF_8), iC, 5, true);
        int i2 = (int) s90VarF2.d;
        map.put(str2, Integer.valueOf(i2));
        arrayList.add(s90VarF2);
        return i2;
    }

    public int startMap() {
        return this.b.size();
    }

    public int startVector() {
        return this.b.size();
    }

    public void putFloat(float f) {
        putFloat((String) null, f);
    }

    public void putFloat(double d) {
        putFloat((String) null, d);
    }

    public void putUInt64(BigInteger bigInteger) {
        putUInt64(null, bigInteger.longValue());
    }

    public void putFloat(String str, double d) {
        this.b.add(new s90(c(str), 3, d));
    }

    public int putBlob(byte[] bArr) {
        return putBlob(null, bArr);
    }

    public void putBoolean(boolean z) {
        putBoolean(null, z);
    }

    public FlexBuffersBuilder() {
        this(256);
    }

    @Deprecated
    public FlexBuffersBuilder(ByteBuffer byteBuffer, int i) {
        this(new ArrayReadWriteBuf(byteBuffer.array()), i);
    }

    public FlexBuffersBuilder(int i) {
        this(new ArrayReadWriteBuf(i), 1);
    }

    public FlexBuffersBuilder(ByteBuffer byteBuffer) {
        this(byteBuffer, 1);
    }

    public void putUInt(long j) {
        putUInt(null, j);
    }

    public void putUInt(int i) {
        putUInt(null, i);
    }

    public int putString(String str) {
        return putString(null, str);
    }

    public void putInt(String str, int i) {
        putInt(str, i);
    }

    public void putInt(int i) {
        putInt((String) null, i);
    }

    public void putInt(long j) {
        putInt((String) null, j);
    }
}
