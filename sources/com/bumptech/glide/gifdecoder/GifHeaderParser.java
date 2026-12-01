package com.bumptech.glide.gifdecoder;

import android.util.Log;
import defpackage.eg0;
import defpackage.my1;
import defpackage.r72;
import java.nio.BufferUnderflowException;
import java.nio.ByteBuffer;
import java.nio.ByteOrder;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class GifHeaderParser {
    public ByteBuffer b;
    public GifHeader c;
    public final byte[] a = new byte[256];
    public int d = 0;

    public final boolean a() {
        return this.c.b != 0;
    }

    public final int b() {
        try {
            return this.b.get() & r72.MAX_VALUE;
        } catch (Exception unused) {
            this.c.b = (byte) 1;
            return 0;
        }
    }

    public final void c() {
        int iB = b();
        this.d = iB;
        if (iB <= 0) {
            return;
        }
        int i = 0;
        int i2 = 0;
        while (true) {
            try {
                int i3 = this.d;
                if (i >= i3) {
                    return;
                }
                i2 = i3 - i;
                this.b.get(this.a, i, i2);
                i += i2;
            } catch (Exception e) {
                if (Log.isLoggable("GifHeaderParser", 3)) {
                    Log.d("GifHeaderParser", "Error Reading Block n: " + i + " count: " + i2 + " blockSize: " + this.d, e);
                }
                this.c.b = (byte) 1;
                return;
            }
        }
    }

    public void clear() {
        this.b = null;
        this.c = null;
    }

    public final int[] d(int i) {
        byte[] bArr = new byte[i * 3];
        int[] iArr = null;
        try {
            this.b.get(bArr);
            iArr = new int[256];
            int i2 = 0;
            int i3 = 0;
            while (i2 < i) {
                int i4 = bArr[i3] & r72.MAX_VALUE;
                int i5 = i3 + 2;
                int i6 = bArr[i3 + 1] & r72.MAX_VALUE;
                i3 += 3;
                int i7 = i2 + 1;
                iArr[i2] = (i6 << 8) | (i4 << 16) | (-16777216) | (bArr[i5] & r72.MAX_VALUE);
                i2 = i7;
            }
            return iArr;
        } catch (BufferUnderflowException e) {
            if (Log.isLoggable("GifHeaderParser", 3)) {
                Log.d("GifHeaderParser", "Format Error Reading Color Table", e);
            }
            this.c.b = (byte) 1;
            return iArr;
        }
    }

    public final void e(int i) {
        byte[] bArr;
        boolean z = false;
        while (!z && !a() && this.c.c <= i) {
            int iB = b();
            if (iB == 33) {
                int iB2 = b();
                if (iB2 == 1) {
                    g();
                } else if (iB2 == 249) {
                    this.c.d = new eg0();
                    b();
                    int iB3 = b();
                    eg0 eg0Var = this.c.d;
                    int i2 = (iB3 & 28) >> 2;
                    eg0Var.g = i2;
                    if (i2 == 0) {
                        eg0Var.g = 1;
                    }
                    eg0Var.f = (iB3 & 1) != 0;
                    short s = this.b.getShort();
                    if (s < 2) {
                        s = 10;
                    }
                    eg0 eg0Var2 = this.c.d;
                    eg0Var2.i = s * 10;
                    eg0Var2.h = b();
                    b();
                } else if (iB2 == 254) {
                    g();
                } else if (iB2 != 255) {
                    g();
                } else {
                    c();
                    StringBuilder sb = new StringBuilder();
                    int i3 = 0;
                    while (true) {
                        bArr = this.a;
                        if (i3 >= 11) {
                            break;
                        }
                        sb.append((char) bArr[i3]);
                        i3++;
                    }
                    if (sb.toString().equals("NETSCAPE2.0")) {
                        do {
                            c();
                            if (bArr[0] == 1) {
                                this.c.l = (bArr[1] & r72.MAX_VALUE) | ((bArr[2] & r72.MAX_VALUE) << 8);
                            }
                            if (this.d <= 0) {
                                break;
                            }
                        } while (!a());
                    } else {
                        g();
                    }
                }
            } else if (iB == 44) {
                GifHeader gifHeader = this.c;
                eg0 eg0Var3 = gifHeader.d;
                if (eg0Var3 == null) {
                    eg0Var3 = new eg0();
                    gifHeader.d = eg0Var3;
                }
                eg0Var3.a = this.b.getShort();
                this.c.d.b = this.b.getShort();
                this.c.d.c = this.b.getShort();
                this.c.d.d = this.b.getShort();
                int iB4 = b();
                boolean z2 = (iB4 & 128) != 0;
                int iPow = (int) Math.pow(2.0d, (iB4 & 7) + 1);
                eg0 eg0Var4 = this.c.d;
                eg0Var4.e = (iB4 & 64) != 0;
                if (z2) {
                    eg0Var4.k = d(iPow);
                } else {
                    eg0Var4.k = null;
                }
                this.c.d.j = this.b.position();
                b();
                g();
                if (!a()) {
                    GifHeader gifHeader2 = this.c;
                    gifHeader2.c++;
                    gifHeader2.e.add(gifHeader2.d);
                }
            } else if (iB != 59) {
                this.c.b = (byte) 1;
            } else {
                z = true;
            }
        }
    }

    public final void f() {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 6; i++) {
            sb.append((char) b());
        }
        boolean zStartsWith = sb.toString().startsWith("GIF");
        GifHeader gifHeader = this.c;
        if (!zStartsWith) {
            gifHeader.b = (byte) 1;
            return;
        }
        gifHeader.f = this.b.getShort();
        this.c.g = this.b.getShort();
        int iB = b();
        GifHeader gifHeader2 = this.c;
        gifHeader2.h = (iB & 128) != 0;
        gifHeader2.i = (int) Math.pow(2.0d, (iB & 7) + 1);
        this.c.j = b();
        GifHeader gifHeader3 = this.c;
        b();
        gifHeader3.getClass();
        if (!this.c.h || a()) {
            return;
        }
        GifHeader gifHeader4 = this.c;
        gifHeader4.a = d(gifHeader4.i);
        GifHeader gifHeader5 = this.c;
        gifHeader5.k = gifHeader5.a[gifHeader5.j];
    }

    public final void g() {
        int iB;
        do {
            iB = b();
            this.b.position(Math.min(this.b.position() + iB, this.b.limit()));
        } while (iB > 0);
    }

    public boolean isAnimated() {
        f();
        if (!a()) {
            e(2);
        }
        return this.c.c > 1;
    }

    public GifHeader parseHeader() {
        if (this.b == null) {
            my1.k("You must call setData() before parseHeader()");
            return null;
        }
        if (a()) {
            return this.c;
        }
        f();
        if (!a()) {
            e(Integer.MAX_VALUE);
            GifHeader gifHeader = this.c;
            if (gifHeader.c < 0) {
                gifHeader.b = (byte) 1;
            }
        }
        return this.c;
    }

    public GifHeaderParser setData(ByteBuffer byteBuffer) {
        this.b = null;
        Arrays.fill(this.a, (byte) 0);
        this.c = new GifHeader();
        this.d = 0;
        ByteBuffer byteBufferAsReadOnlyBuffer = byteBuffer.asReadOnlyBuffer();
        this.b = byteBufferAsReadOnlyBuffer;
        byteBufferAsReadOnlyBuffer.position(0);
        this.b.order(ByteOrder.LITTLE_ENDIAN);
        return this;
    }

    public GifHeaderParser setData(byte[] bArr) {
        if (bArr != null) {
            setData(ByteBuffer.wrap(bArr));
            return this;
        }
        this.b = null;
        this.c.b = (byte) 2;
        return this;
    }
}
