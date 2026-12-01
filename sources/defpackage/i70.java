package defpackage;

import android.util.Log;
import androidx.exifinterface.media.ExifInterface;
import androidx.exifinterface.media.b;
import java.io.IOException;
import java.io.InputStream;
import java.io.Serializable;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i70 {
    public static final long BYTES_OFFSET_UNKNOWN = -1;
    public final byte[] bytes;
    public final long bytesOffset;
    public final int format;
    public final int numberOfComponents;

    public i70(long j, byte[] bArr, int i, int i2) {
        this.format = i;
        this.numberOfComponents = i2;
        this.bytesOffset = j;
        this.bytes = bArr;
    }

    public static i70 a(String str) {
        if (str.length() == 1 && str.charAt(0) >= '0' && str.charAt(0) <= '1') {
            return new i70(1, 1, new byte[]{(byte) (str.charAt(0) - '0')});
        }
        byte[] bytes = str.getBytes(ExifInterface.e0);
        return new i70(1, bytes.length, bytes);
    }

    public static i70 b(String str) {
        byte[] bytes = str.concat("\u0000").getBytes(ExifInterface.e0);
        return new i70(2, bytes.length, bytes);
    }

    public static i70 c(long j, ByteOrder byteOrder) {
        return d(new long[]{j}, byteOrder);
    }

    public static i70 d(long[] jArr, ByteOrder byteOrder) {
        ByteBuffer byteBufferWrap = ByteBuffer.wrap(new byte[ExifInterface.V[4] * jArr.length]);
        byteBufferWrap.order(byteOrder);
        for (long j : jArr) {
            byteBufferWrap.putInt((int) j);
        }
        return new i70(4, jArr.length, byteBufferWrap.array());
    }

    public static i70 e(k70[] k70VarArr, ByteOrder byteOrder) {
        ByteBuffer byteBufferWrap = ByteBuffer.wrap(new byte[ExifInterface.V[5] * k70VarArr.length]);
        byteBufferWrap.order(byteOrder);
        for (k70 k70Var : k70VarArr) {
            byteBufferWrap.putInt((int) k70Var.numerator);
            byteBufferWrap.putInt((int) k70Var.denominator);
        }
        return new i70(5, k70VarArr.length, byteBufferWrap.array());
    }

    public static i70 f(int i, ByteOrder byteOrder) {
        return g(new int[]{i}, byteOrder);
    }

    public static i70 g(int[] iArr, ByteOrder byteOrder) {
        ByteBuffer byteBufferWrap = ByteBuffer.wrap(new byte[ExifInterface.V[3] * iArr.length]);
        byteBufferWrap.order(byteOrder);
        for (int i : iArr) {
            byteBufferWrap.putShort((short) i);
        }
        return new i70(3, iArr.length, byteBufferWrap.array());
    }

    public final double h(ByteOrder byteOrder) throws Throwable {
        Object objK = k(byteOrder);
        if (objK == null) {
            throw new NumberFormatException("NULL can't be converted to a double value");
        }
        if (objK instanceof String) {
            return Double.parseDouble((String) objK);
        }
        if (objK instanceof long[]) {
            long[] jArr = (long[]) objK;
            if (jArr.length == 1) {
                return jArr[0];
            }
            throw new NumberFormatException("There are more than one component");
        }
        if (objK instanceof int[]) {
            int[] iArr = (int[]) objK;
            if (iArr.length == 1) {
                return iArr[0];
            }
            throw new NumberFormatException("There are more than one component");
        }
        if (objK instanceof double[]) {
            double[] dArr = (double[]) objK;
            if (dArr.length == 1) {
                return dArr[0];
            }
            throw new NumberFormatException("There are more than one component");
        }
        if (!(objK instanceof k70[])) {
            throw new NumberFormatException("Couldn't find a double value");
        }
        k70[] k70VarArr = (k70[]) objK;
        if (k70VarArr.length != 1) {
            throw new NumberFormatException("There are more than one component");
        }
        k70 k70Var = k70VarArr[0];
        return k70Var.numerator / k70Var.denominator;
    }

    public final int i(ByteOrder byteOrder) throws Throwable {
        Object objK = k(byteOrder);
        if (objK == null) {
            throw new NumberFormatException("NULL can't be converted to a integer value");
        }
        if (objK instanceof String) {
            return Integer.parseInt((String) objK);
        }
        if (objK instanceof long[]) {
            long[] jArr = (long[]) objK;
            if (jArr.length == 1) {
                return (int) jArr[0];
            }
            throw new NumberFormatException("There are more than one component");
        }
        if (!(objK instanceof int[])) {
            throw new NumberFormatException("Couldn't find a integer value");
        }
        int[] iArr = (int[]) objK;
        if (iArr.length == 1) {
            return iArr[0];
        }
        throw new NumberFormatException("There are more than one component");
    }

    public final String j(ByteOrder byteOrder) throws Throwable {
        Object objK = k(byteOrder);
        if (objK == null) {
            return null;
        }
        if (objK instanceof String) {
            return (String) objK;
        }
        StringBuilder sb = new StringBuilder();
        int i = 0;
        if (objK instanceof long[]) {
            long[] jArr = (long[]) objK;
            while (i < jArr.length) {
                sb.append(jArr[i]);
                i++;
                if (i != jArr.length) {
                    sb.append(",");
                }
            }
            return sb.toString();
        }
        if (objK instanceof int[]) {
            int[] iArr = (int[]) objK;
            while (i < iArr.length) {
                sb.append(iArr[i]);
                i++;
                if (i != iArr.length) {
                    sb.append(",");
                }
            }
            return sb.toString();
        }
        if (objK instanceof double[]) {
            double[] dArr = (double[]) objK;
            while (i < dArr.length) {
                sb.append(dArr[i]);
                i++;
                if (i != dArr.length) {
                    sb.append(",");
                }
            }
            return sb.toString();
        }
        if (!(objK instanceof k70[])) {
            return null;
        }
        k70[] k70VarArr = (k70[]) objK;
        while (i < k70VarArr.length) {
            sb.append(k70VarArr[i].numerator);
            sb.append('/');
            sb.append(k70VarArr[i].denominator);
            i++;
            if (i != k70VarArr.length) {
                sb.append(",");
            }
        }
        return sb.toString();
    }

    /* JADX WARN: Code duplicated, block: B:106:0x0155 A[EXC_TOP_SPLITTER, SYNTHETIC] */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Not initialized variable reg: 3, insn: 0x0034: MOVE (r2 I:??[OBJECT, ARRAY]) = (r3 I:??[OBJECT, ARRAY]) (LINE:53), block:B:18:0x0034 */
    /* JADX WARN: Type inference failed for: r13v29, types: [java.io.Serializable] */
    /* JADX WARN: Type inference failed for: r13v32 */
    /* JADX WARN: Type inference failed for: r13v33 */
    /* JADX WARN: Type inference failed for: r13v34 */
    /* JADX WARN: Type inference failed for: r13v35 */
    /* JADX WARN: Type inference failed for: r13v36 */
    /* JADX WARN: Type inference failed for: r13v37 */
    /* JADX WARN: Type inference failed for: r13v38 */
    /* JADX WARN: Type inference failed for: r13v39 */
    /* JADX WARN: Type inference failed for: r13v40 */
    public final Serializable k(ByteOrder byteOrder) throws Throwable {
        b bVar;
        InputStream inputStream;
        byte b;
        String str;
        byte b2;
        ?? str2;
        InputStream inputStream2 = null;
        try {
            try {
                bVar = new b(this.bytes);
                try {
                    bVar.a = byteOrder;
                    int length = 0;
                    switch (this.format) {
                        case 1:
                        case 6:
                            byte[] bArr = this.bytes;
                            if (bArr.length != 1 || (b = bArr[0]) < 0 || b > 1) {
                                str2 = new String(bArr, ExifInterface.e0);
                                try {
                                    bVar.close();
                                    return str2;
                                } catch (IOException e) {
                                    Log.e("ExifInterface", "IOException occurred while closing InputStream", e);
                                    return str2;
                                }
                            }
                            str = new String(new char[]{(char) (b + 48)});
                            try {
                                bVar.close();
                                return str;
                            } catch (IOException e2) {
                                Log.e("ExifInterface", "IOException occurred while closing InputStream", e2);
                                return str;
                            }
                        case 2:
                        case 7:
                            if (this.numberOfComponents >= ExifInterface.W.length) {
                                int i = 0;
                                while (true) {
                                    byte[] bArr2 = ExifInterface.W;
                                    if (i >= bArr2.length) {
                                        length = bArr2.length;
                                    } else if (this.bytes[i] == bArr2[i]) {
                                        i++;
                                    }
                                }
                            }
                            StringBuilder sb = new StringBuilder();
                            while (length < this.numberOfComponents && (b2 = this.bytes[length]) != 0) {
                                if (b2 >= 32) {
                                    sb.append((char) b2);
                                } else {
                                    sb.append('?');
                                }
                                length++;
                            }
                            str = sb.toString();
                            bVar.close();
                            return str;
                        case 3:
                            int[] iArr = new int[this.numberOfComponents];
                            while (true) {
                                str2 = iArr;
                                if (length < this.numberOfComponents) {
                                    iArr[length] = bVar.readUnsignedShort();
                                    length++;
                                }
                                bVar.close();
                                return str2;
                            }
                        case 4:
                            long[] jArr = new long[this.numberOfComponents];
                            while (true) {
                                str2 = jArr;
                                if (length < this.numberOfComponents) {
                                    jArr[length] = ((long) bVar.readInt()) & 4294967295L;
                                    length++;
                                }
                                bVar.close();
                                return str2;
                            }
                        case 5:
                            k70[] k70VarArr = new k70[this.numberOfComponents];
                            while (true) {
                                str2 = k70VarArr;
                                if (length < this.numberOfComponents) {
                                    k70VarArr[length] = new k70(((long) bVar.readInt()) & 4294967295L, ((long) bVar.readInt()) & 4294967295L);
                                    length++;
                                }
                                bVar.close();
                                return str2;
                            }
                        case 8:
                            int[] iArr2 = new int[this.numberOfComponents];
                            while (true) {
                                str2 = iArr2;
                                if (length < this.numberOfComponents) {
                                    iArr2[length] = bVar.readShort();
                                    length++;
                                }
                                bVar.close();
                                return str2;
                            }
                        case 9:
                            int[] iArr3 = new int[this.numberOfComponents];
                            while (true) {
                                str2 = iArr3;
                                if (length < this.numberOfComponents) {
                                    iArr3[length] = bVar.readInt();
                                    length++;
                                }
                                bVar.close();
                                return str2;
                            }
                        case 10:
                            k70[] k70VarArr2 = new k70[this.numberOfComponents];
                            while (true) {
                                str2 = k70VarArr2;
                                if (length < this.numberOfComponents) {
                                    k70VarArr2[length] = new k70(bVar.readInt(), bVar.readInt());
                                    length++;
                                }
                                bVar.close();
                                return str2;
                            }
                        case 11:
                            double[] dArr = new double[this.numberOfComponents];
                            while (true) {
                                str2 = dArr;
                                if (length < this.numberOfComponents) {
                                    dArr[length] = bVar.readFloat();
                                    length++;
                                }
                                bVar.close();
                                return str2;
                            }
                        case 12:
                            double[] dArr2 = new double[this.numberOfComponents];
                            while (true) {
                                str2 = dArr2;
                                if (length < this.numberOfComponents) {
                                    dArr2[length] = bVar.readDouble();
                                    length++;
                                }
                                bVar.close();
                                return str2;
                            }
                        default:
                            try {
                                bVar.close();
                                return null;
                            } catch (IOException e3) {
                                Log.e("ExifInterface", "IOException occurred while closing InputStream", e3);
                                return null;
                            }
                    }
                } catch (IOException e4) {
                    e = e4;
                    Log.w("ExifInterface", "IOException occurred during reading a value", e);
                    if (bVar != null) {
                        try {
                            bVar.close();
                        } catch (IOException e5) {
                            Log.e("ExifInterface", "IOException occurred while closing InputStream", e5);
                        }
                    }
                    return null;
                }
            } catch (IOException e6) {
                e = e6;
                bVar = null;
            } catch (Throwable th) {
                th = th;
                if (inputStream2 != null) {
                    try {
                        inputStream2.close();
                    } catch (IOException e7) {
                        Log.e("ExifInterface", "IOException occurred while closing InputStream", e7);
                    }
                }
                throw th;
            }
        } catch (Throwable th2) {
            th = th2;
            inputStream2 = inputStream;
            if (inputStream2 != null) {
                inputStream2.close();
            }
            throw th;
        }
    }

    public final String toString() {
        StringBuilder sb = new StringBuilder("(");
        sb.append(ExifInterface.U[this.format]);
        sb.append(", data length:");
        return b2.r(sb, ")", this.bytes.length);
    }

    public i70(int i, int i2, byte[] bArr) {
        this(-1L, bArr, i, i2);
    }
}
