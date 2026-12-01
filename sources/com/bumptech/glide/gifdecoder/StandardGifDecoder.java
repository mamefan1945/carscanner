package com.bumptech.glide.gifdecoder;

import android.graphics.Bitmap;
import android.util.Log;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.fragment.app.FragmentTransaction;
import defpackage.eg0;
import defpackage.p11;
import defpackage.r72;
import java.io.ByteArrayOutputStream;
import java.io.IOException;
import java.io.InputStream;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.util.ArrayList;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class StandardGifDecoder implements GifDecoder {
    public int[] a;
    public final int[] b;
    public final GifDecoder.BitmapProvider c;
    public ByteBuffer d;
    public byte[] e;
    public GifHeaderParser f;
    public short[] g;
    public byte[] h;
    public byte[] i;
    public byte[] j;
    public int[] k;
    public int l;
    public GifHeader m;
    public Bitmap n;
    public boolean o;
    public byte p;
    public int q;
    public int r;
    public int s;
    public Boolean t;
    public Bitmap.Config u;

    public StandardGifDecoder(GifDecoder.BitmapProvider bitmapProvider) {
        this.b = new int[256];
        this.u = Bitmap.Config.ARGB_8888;
        this.c = bitmapProvider;
        this.m = new GifHeader();
    }

    public final Bitmap a() {
        Boolean bool = this.t;
        Bitmap bitmapObtain = this.c.obtain(this.s, this.r, (bool == null || bool.booleanValue()) ? Bitmap.Config.ARGB_8888 : this.u);
        bitmapObtain.setHasAlpha(true);
        return bitmapObtain;
    }

    @Override // com.bumptech.glide.gifdecoder.GifDecoder
    public void advance() {
        this.l = (this.l + 1) % this.m.c;
    }

    /* JADX WARN: Code duplicated, block: B:26:0x0043  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r6v12 */
    /* JADX WARN: Type inference failed for: r6v13 */
    /* JADX WARN: Type inference failed for: r6v14 */
    /* JADX WARN: Type inference failed for: r6v19, types: [short] */
    /* JADX WARN: Type inference failed for: r6v21 */
    public final Bitmap b(eg0 eg0Var, eg0 eg0Var2) {
        byte b;
        int i;
        int i2;
        int i3;
        int i4;
        int[] iArr;
        int i5;
        int i6;
        short s;
        int i7;
        Bitmap bitmap;
        int i8;
        int[] iArr2 = this.k;
        GifDecoder.BitmapProvider bitmapProvider = this.c;
        byte b2 = 0;
        if (eg0Var2 == null) {
            Bitmap bitmap2 = this.n;
            if (bitmap2 != null) {
                bitmapProvider.release(bitmap2);
            }
            this.n = null;
            Arrays.fill(iArr2, 0);
        }
        if (eg0Var2 != null && eg0Var2.g == 3 && this.n == null) {
            Arrays.fill(iArr2, 0);
        }
        if (eg0Var2 != null && (i7 = eg0Var2.g) > 0) {
            if (i7 == 2) {
                if (eg0Var.f) {
                    i8 = 0;
                } else {
                    GifHeader gifHeader = this.m;
                    i8 = gifHeader.k;
                    if (eg0Var.k != null && gifHeader.j == eg0Var.h) {
                        i8 = 0;
                    }
                }
                int i9 = eg0Var2.d;
                int i10 = this.q;
                int i11 = i9 / i10;
                int i12 = eg0Var2.b / i10;
                int i13 = eg0Var2.c / i10;
                int i14 = eg0Var2.a / i10;
                int i15 = this.s;
                int i16 = (i12 * i15) + i14;
                int i17 = (i11 * i15) + i16;
                while (i16 < i17) {
                    int i18 = i16 + i13;
                    for (int i19 = i16; i19 < i18; i19++) {
                        iArr2[i19] = i8;
                    }
                    i16 += this.s;
                }
            } else if (i7 == 3 && (bitmap = this.n) != null) {
                int i20 = this.s;
                bitmap.getPixels(iArr2, 0, i20, 0, 0, i20, this.r);
            }
        }
        int[] iArr3 = iArr2;
        this.d.position(eg0Var.j);
        int i21 = eg0Var.c * eg0Var.d;
        byte[] bArrObtainByteArray = this.j;
        if (bArrObtainByteArray == null || bArrObtainByteArray.length < i21) {
            bArrObtainByteArray = bitmapProvider.obtainByteArray(i21);
            this.j = bArrObtainByteArray;
        }
        short[] sArr = this.g;
        if (sArr == null) {
            sArr = new short[4096];
            this.g = sArr;
        }
        byte[] bArr = this.h;
        if (bArr == null) {
            bArr = new byte[4096];
            this.h = bArr;
        }
        byte[] bArr2 = this.i;
        if (bArr2 == null) {
            bArr2 = new byte[FragmentTransaction.TRANSIT_FRAGMENT_OPEN];
            this.i = bArr2;
        }
        int i22 = this.d.get() & r72.MAX_VALUE;
        int i23 = 1;
        int i24 = 1 << i22;
        int i25 = i24 + 1;
        int i26 = i24 + 2;
        int i27 = i22 + 1;
        int i28 = (1 << i27) - 1;
        int i29 = 0;
        while (i29 < i24) {
            sArr[i29] = 0;
            bArr[i29] = (byte) i29;
            i29++;
            i23 = i23;
        }
        int i30 = i23;
        byte[] bArr3 = this.e;
        int i31 = i27;
        int i32 = 0;
        int i33 = 0;
        int i34 = 0;
        int i35 = 0;
        int i36 = 0;
        int i37 = 0;
        int i38 = 0;
        int i39 = 0;
        int i40 = i26;
        int i41 = i28;
        int i42 = -1;
        while (true) {
            if (i32 >= i21) {
                iArr3 = iArr3;
                b = b2;
                break;
            }
            if (i33 == 0) {
                i6 = -1;
                int i43 = this.d.get() & r72.MAX_VALUE;
                if (i43 > 0) {
                    ByteBuffer byteBuffer = this.d;
                    byteBuffer.get(this.e, 0, Math.min(i43, byteBuffer.remaining()));
                }
                if (i43 <= 0) {
                    this.p = (byte) 3;
                    b = 0;
                    break;
                }
                i33 = i43;
                i34 = 0;
            } else {
                iArr3 = iArr3;
                sArr = sArr;
                i6 = -1;
            }
            i36 += (bArr3[i34] & r72.MAX_VALUE) << i35;
            i34++;
            i33--;
            i35 += 8;
            i40 = i40;
            i31 = i31;
            i42 = i42;
            i38 = i38;
            while (true) {
                i35 = i35;
                if (i35 < i31) {
                    b2 = 0;
                    break;
                }
                int i44 = i36 & i41;
                i36 >>= i31;
                i35 -= i31;
                if (i44 == i24) {
                    i31 = i27;
                    i40 = i26;
                    i41 = i28;
                    i35 = i35;
                    i42 = i6;
                } else {
                    if (i44 == i25) {
                        b2 = 0;
                        break;
                    }
                    int i45 = i32;
                    if (i42 == i6) {
                        bArrObtainByteArray[i37] = bArr[i44];
                        i37++;
                        i32 = i45 + 1;
                        i42 = i44;
                        i38 = i42;
                    } else {
                        if (i44 >= i40) {
                            bArr2[i39] = (byte) i38;
                            i39++;
                            s = i42;
                        } else {
                            s = i44;
                        }
                        while (s >= i24) {
                            bArr2[i39] = bArr[s];
                            i39++;
                            s = sArr[s];
                        }
                        i38 = bArr[s] & r72.MAX_VALUE;
                        byte b3 = (byte) i38;
                        bArrObtainByteArray[i37] = b3;
                        while (true) {
                            i37++;
                            i45++;
                            if (i39 <= 0) {
                                break;
                            }
                            i39--;
                            bArrObtainByteArray[i37] = bArr2[i39];
                        }
                        if (i40 < 4096) {
                            sArr[i40] = (short) i42;
                            bArr[i40] = b3;
                            i40++;
                            if ((i40 & i41) == 0 && i40 < 4096) {
                                i31++;
                                i41 += i40;
                            }
                        }
                        i32 = i45;
                        i42 = i44;
                    }
                    i6 = -1;
                }
            }
        }
        Arrays.fill(bArrObtainByteArray, i37, i21, b);
        if (eg0Var.e || this.q != i30) {
            int[] iArr4 = this.k;
            int i46 = eg0Var.d;
            int i47 = this.q;
            int i48 = i46 / i47;
            int i49 = eg0Var.b / i47;
            int i50 = eg0Var.c / i47;
            int i51 = eg0Var.a / i47;
            boolean z = this.l == 0;
            int i52 = this.s;
            int i53 = this.r;
            byte[] bArr4 = this.j;
            int[] iArr5 = this.a;
            Boolean bool = this.t;
            int i54 = 8;
            int i55 = 0;
            int i56 = 1;
            int i57 = 0;
            while (i57 < i48) {
                int[] iArr6 = iArr4;
                if (eg0Var.e) {
                    if (i55 >= i48) {
                        i56++;
                        if (i56 == 2) {
                            i55 = 4;
                        } else if (i56 == 3) {
                            i54 = 4;
                            i55 = 2;
                        } else if (i56 == 4) {
                            i55 = 1;
                            i54 = 2;
                        }
                    }
                    i = i55 + i54;
                } else {
                    i = i55;
                    i55 = i57;
                }
                int i58 = i55 + i49;
                int i59 = i;
                boolean z2 = i47 == 1;
                if (i58 < i53) {
                    int i60 = i58 * i52;
                    int i61 = i60 + i51;
                    boolean z3 = z2;
                    int i62 = i61 + i50;
                    int i63 = i60 + i52;
                    if (i63 < i62) {
                        i62 = i63;
                    }
                    i2 = i48;
                    int i64 = i57 * i47 * eg0Var.c;
                    if (z3) {
                        int i65 = i61;
                        while (i65 < i62) {
                            int i66 = i65;
                            int i67 = iArr5[bArr4[i64] & r72.MAX_VALUE];
                            if (i67 != 0) {
                                iArr6[i66] = i67;
                            } else if (z && bool == null) {
                                bool = Boolean.TRUE;
                            }
                            i64 += i47;
                            i65 = i66 + 1;
                        }
                    } else {
                        int i68 = ((i62 - i61) * i47) + i64;
                        i3 = i47;
                        int i69 = i61;
                        while (i69 < i62) {
                            int i70 = i62;
                            int i71 = eg0Var.c;
                            int i72 = i69;
                            int i73 = i64;
                            int i74 = 0;
                            int i75 = 0;
                            int i76 = 0;
                            int i77 = 0;
                            int i78 = 0;
                            while (true) {
                                if (i73 >= this.q + i64) {
                                    i4 = i49;
                                    break;
                                }
                                byte[] bArr5 = this.j;
                                i4 = i49;
                                if (i73 >= bArr5.length || i73 >= i68) {
                                    break;
                                }
                                int i79 = this.a[bArr5[i73] & r72.MAX_VALUE];
                                if (i79 != 0) {
                                    i74 += (i79 >> 24) & p11.ACTION_MASK;
                                    i75 += (i79 >> 16) & p11.ACTION_MASK;
                                    i76 += (i79 >> 8) & p11.ACTION_MASK;
                                    i77 += i79 & p11.ACTION_MASK;
                                    i78++;
                                }
                                i73++;
                                i49 = i4;
                            }
                            int i80 = i64 + i71;
                            int i81 = i80;
                            while (i81 < this.q + i80) {
                                byte[] bArr6 = this.j;
                                int i82 = i80;
                                if (i81 >= bArr6.length || i81 >= i68) {
                                    break;
                                }
                                int i83 = this.a[bArr6[i81] & r72.MAX_VALUE];
                                if (i83 != 0) {
                                    i74 += (i83 >> 24) & p11.ACTION_MASK;
                                    i75 += (i83 >> 16) & p11.ACTION_MASK;
                                    i76 += (i83 >> 8) & p11.ACTION_MASK;
                                    i77 += i83 & p11.ACTION_MASK;
                                    i78++;
                                }
                                i81++;
                                i80 = i82;
                            }
                            int i84 = i78 == 0 ? 0 : ((i74 / i78) << 24) | ((i75 / i78) << 16) | ((i76 / i78) << 8) | (i77 / i78);
                            if (i84 != 0) {
                                iArr6[i72] = i84;
                            } else if (z && bool == null) {
                                bool = Boolean.TRUE;
                            }
                            i64 += i3;
                            i69 = i72 + 1;
                            i62 = i70;
                            i49 = i4;
                        }
                    }
                    i57++;
                    iArr4 = iArr6;
                    i55 = i59;
                    i47 = i3;
                    i48 = i2;
                    i49 = i49;
                } else {
                    i2 = i48;
                }
                i3 = i47;
                i57++;
                iArr4 = iArr6;
                i55 = i59;
                i47 = i3;
                i48 = i2;
                i49 = i49;
            }
            if (this.t == null) {
                this.t = Boolean.valueOf(bool == null ? false : bool.booleanValue());
            }
        } else {
            int[] iArr7 = this.k;
            int i85 = eg0Var.d;
            int i86 = eg0Var.b;
            int i87 = eg0Var.c;
            int i88 = eg0Var.a;
            byte b4 = this.l == 0 ? (byte) 1 : b;
            int i89 = this.s;
            byte[] bArr7 = this.j;
            int[] iArr8 = this.a;
            byte b5 = -1;
            for (int i90 = b; i90 < i85; i90++) {
                int i91 = (i90 + i86) * i89;
                int i92 = i91 + i88;
                int i93 = i92 + i87;
                int i94 = i91 + i89;
                if (i94 < i93) {
                    i93 = i94;
                }
                int i95 = eg0Var.c * i90;
                while (i92 < i93) {
                    int[] iArr9 = iArr7;
                    byte b6 = bArr7[i95];
                    int i96 = i85;
                    int i97 = b6 & r72.MAX_VALUE;
                    if (i97 != b5) {
                        int i98 = iArr8[i97];
                        if (i98 != 0) {
                            iArr9[i92] = i98;
                        } else {
                            b5 = b6;
                        }
                    }
                    i95++;
                    i92++;
                    iArr7 = iArr9;
                    i85 = i96;
                }
            }
            Boolean bool2 = this.t;
            this.t = Boolean.valueOf((bool2 != null && bool2.booleanValue()) || !(this.t != null || b4 == 0 || b5 == -1));
        }
        if (this.o && ((i5 = eg0Var.g) == 0 || i5 == 1)) {
            Bitmap bitmapA = this.n;
            if (bitmapA == null) {
                bitmapA = a();
                this.n = bitmapA;
            }
            int i99 = this.s;
            iArr = iArr3;
            bitmapA.setPixels(iArr, 0, i99, 0, 0, i99, this.r);
        } else {
            iArr = iArr3;
        }
        Bitmap bitmapA2 = a();
        int i100 = this.s;
        bitmapA2.setPixels(iArr, 0, i100, 0, 0, i100, this.r);
        return bitmapA2;
    }

    @Override // com.bumptech.glide.gifdecoder.GifDecoder
    public void clear() {
        this.m = null;
        byte[] bArr = this.j;
        GifDecoder.BitmapProvider bitmapProvider = this.c;
        if (bArr != null) {
            bitmapProvider.release(bArr);
        }
        int[] iArr = this.k;
        if (iArr != null) {
            bitmapProvider.release(iArr);
        }
        Bitmap bitmap = this.n;
        if (bitmap != null) {
            bitmapProvider.release(bitmap);
        }
        this.n = null;
        this.d = null;
        this.t = null;
        byte[] bArr2 = this.e;
        if (bArr2 != null) {
            bitmapProvider.release(bArr2);
        }
    }

    @Override // com.bumptech.glide.gifdecoder.GifDecoder
    public int getByteSize() {
        return (this.k.length * 4) + this.d.limit() + this.j.length;
    }

    @Override // com.bumptech.glide.gifdecoder.GifDecoder
    public int getCurrentFrameIndex() {
        return this.l;
    }

    @Override // com.bumptech.glide.gifdecoder.GifDecoder
    public ByteBuffer getData() {
        return this.d;
    }

    public int getDelay(int i) {
        if (i < 0) {
            return -1;
        }
        GifHeader gifHeader = this.m;
        if (i < gifHeader.c) {
            return ((eg0) gifHeader.e.get(i)).i;
        }
        return -1;
    }

    @Override // com.bumptech.glide.gifdecoder.GifDecoder
    public int getFrameCount() {
        return this.m.c;
    }

    public int getHeight() {
        return this.m.g;
    }

    @Deprecated
    public int getLoopCount() {
        int i = this.m.l;
        if (i == -1) {
            return 1;
        }
        return i;
    }

    public int getNetscapeLoopCount() {
        return this.m.l;
    }

    @Override // com.bumptech.glide.gifdecoder.GifDecoder
    public int getNextDelay() {
        int i;
        if (this.m.c <= 0 || (i = this.l) < 0) {
            return 0;
        }
        return getDelay(i);
    }

    @Override // com.bumptech.glide.gifdecoder.GifDecoder
    public synchronized Bitmap getNextFrame() {
        try {
            if (this.m.c <= 0 || this.l < 0) {
                if (Log.isLoggable("StandardGifDecoder", 3)) {
                    Log.d("StandardGifDecoder", "Unable to decode frame, frameCount=" + this.m.c + ", framePointer=" + this.l);
                }
                this.p = (byte) 1;
            }
            byte b = this.p;
            if (b != 1 && b != 2) {
                this.p = (byte) 0;
                if (this.e == null) {
                    this.e = this.c.obtainByteArray(p11.ACTION_MASK);
                }
                eg0 eg0Var = (eg0) this.m.e.get(this.l);
                int i = this.l - 1;
                eg0 eg0Var2 = i >= 0 ? (eg0) this.m.e.get(i) : null;
                int[] iArr = eg0Var.k;
                if (iArr == null) {
                    iArr = this.m.a;
                }
                this.a = iArr;
                if (iArr == null) {
                    if (Log.isLoggable("StandardGifDecoder", 3)) {
                        Log.d("StandardGifDecoder", "No valid color table found for frame #" + this.l);
                    }
                    this.p = (byte) 1;
                    return null;
                }
                if (eg0Var.f) {
                    System.arraycopy(iArr, 0, this.b, 0, iArr.length);
                    int[] iArr2 = this.b;
                    this.a = iArr2;
                    iArr2[eg0Var.h] = 0;
                    if (eg0Var.g == 2 && this.l == 0) {
                        this.t = Boolean.TRUE;
                    }
                }
                return b(eg0Var, eg0Var2);
            }
            if (Log.isLoggable("StandardGifDecoder", 3)) {
                Log.d("StandardGifDecoder", "Unable to decode frame, status=" + ((int) this.p));
            }
            return null;
        } catch (Throwable th) {
            throw th;
        }
    }

    public int getStatus() {
        return this.p;
    }

    @Override // com.bumptech.glide.gifdecoder.GifDecoder
    public int getTotalIterationCount() {
        int i = this.m.l;
        if (i == -1) {
            return 1;
        }
        if (i == 0) {
            return 0;
        }
        return i + 1;
    }

    public int getWidth() {
        return this.m.f;
    }

    public int read(InputStream inputStream, int i) {
        if (inputStream != null) {
            try {
                ByteArrayOutputStream byteArrayOutputStream = new ByteArrayOutputStream(i > 0 ? i + 4096 : 16384);
                byte[] bArr = new byte[AccessibilityNodeInfoCompat.ACTION_COPY];
                while (true) {
                    int i2 = inputStream.read(bArr, 0, AccessibilityNodeInfoCompat.ACTION_COPY);
                    if (i2 == -1) {
                        break;
                    }
                    byteArrayOutputStream.write(bArr, 0, i2);
                }
                byteArrayOutputStream.flush();
                read(byteArrayOutputStream.toByteArray());
            } catch (IOException e) {
                Log.w("StandardGifDecoder", "Error reading data from stream", e);
            }
        } else {
            this.p = (byte) 2;
        }
        if (inputStream != null) {
            try {
                inputStream.close();
            } catch (IOException e2) {
                Log.w("StandardGifDecoder", "Error closing stream", e2);
            }
        }
        return this.p;
    }

    @Override // com.bumptech.glide.gifdecoder.GifDecoder
    public void resetFrameIndex() {
        this.l = -1;
    }

    public synchronized void setData(GifHeader gifHeader, ByteBuffer byteBuffer, int i) {
        try {
            if (i <= 0) {
                throw new IllegalArgumentException("Sample size must be >=0, not: " + i);
            }
            int iHighestOneBit = Integer.highestOneBit(i);
            int i2 = 0;
            this.p = (byte) 0;
            this.m = gifHeader;
            this.l = -1;
            ByteBuffer byteBufferAsReadOnlyBuffer = byteBuffer.asReadOnlyBuffer();
            this.d = byteBufferAsReadOnlyBuffer;
            byteBufferAsReadOnlyBuffer.position(0);
            this.d.order(ByteOrder.LITTLE_ENDIAN);
            this.o = false;
            ArrayList arrayList = gifHeader.e;
            int size = arrayList.size();
            while (i2 < size) {
                Object obj = arrayList.get(i2);
                i2++;
                if (((eg0) obj).g == 3) {
                    this.o = true;
                    break;
                }
            }
            this.q = iHighestOneBit;
            int i3 = gifHeader.f;
            this.s = i3 / iHighestOneBit;
            int i4 = gifHeader.g;
            this.r = i4 / iHighestOneBit;
            this.j = this.c.obtainByteArray(i3 * i4);
            this.k = this.c.obtainIntArray(this.s * this.r);
        } catch (Throwable th) {
            throw th;
        }
    }

    @Override // com.bumptech.glide.gifdecoder.GifDecoder
    public void setDefaultBitmapConfig(Bitmap.Config config) {
        Bitmap.Config config2;
        Bitmap.Config config3 = Bitmap.Config.ARGB_8888;
        if (config == config3 || config == (config2 = Bitmap.Config.RGB_565)) {
            this.u = config;
            return;
        }
        throw new IllegalArgumentException("Unsupported format: " + config + ", must be one of " + config3 + " or " + config2);
    }

    public StandardGifDecoder(GifDecoder.BitmapProvider bitmapProvider, GifHeader gifHeader, ByteBuffer byteBuffer, int i) {
        this(bitmapProvider);
        setData(gifHeader, byteBuffer, i);
    }

    public StandardGifDecoder(GifDecoder.BitmapProvider bitmapProvider, GifHeader gifHeader, ByteBuffer byteBuffer) {
        this(bitmapProvider, gifHeader, byteBuffer, 1);
    }

    public synchronized int read(byte[] bArr) {
        try {
            GifHeaderParser gifHeaderParser = this.f;
            if (gifHeaderParser == null) {
                gifHeaderParser = new GifHeaderParser();
                this.f = gifHeaderParser;
            }
            GifHeader header = gifHeaderParser.setData(bArr).parseHeader();
            this.m = header;
            if (bArr != null) {
                setData(header, bArr);
            }
        } catch (Throwable th) {
            throw th;
        }
        return this.p;
    }

    public synchronized void setData(GifHeader gifHeader, ByteBuffer byteBuffer) {
        setData(gifHeader, byteBuffer, 1);
    }

    public synchronized void setData(GifHeader gifHeader, byte[] bArr) {
        setData(gifHeader, ByteBuffer.wrap(bArr));
    }
}
