package com.microsoft.maui;

import android.graphics.Color;
import android.graphics.LinearGradient;
import android.graphics.Paint;
import android.graphics.RadialGradient;
import android.graphics.Shader;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class PlatformDrawableStyle {
    public boolean a;
    public boolean b = true;
    public int c = 0;
    public int d;
    public int[] e;
    public float[] f;
    public float[] g;
    public Shader h;
    public int i;
    public int j;

    public void applyStyle(Paint paint, int i, int i2, PlatformDrawableStyle platformDrawableStyle) {
        int i3 = this.c;
        Shader shader = null;
        if (i3 == 1) {
            paint.setShader(null);
            paint.setColor(this.d);
            return;
        }
        if (i3 != 2 && i3 != 3) {
            if (platformDrawableStyle != null) {
                platformDrawableStyle.applyStyle(paint, i, i2, null);
                return;
            } else {
                paint.setShader(null);
                paint.setColor(0);
                return;
            }
        }
        paint.setColor(-16777216);
        int i4 = this.c;
        if (i4 != 0 && i4 != 1 && (i != 0 || i2 != 0)) {
            if (i != this.i || i2 != this.j) {
                this.i = i;
                this.j = i2;
                this.h = null;
            }
            if (this.h == null) {
                if (i4 == 2) {
                    float[] fArr = this.g;
                    float f = i;
                    float f2 = i2;
                    this.h = new LinearGradient(fArr[0] * f, fArr[1] * f2, fArr[2] * f, fArr[3] * f2, this.e, this.f, Shader.TileMode.CLAMP);
                } else if (i4 == 3) {
                    float[] fArr2 = this.g;
                    this.h = new RadialGradient(fArr2[0] * i, fArr2[1] * i2, fArr2[2] * Math.max(i, i2), this.e, this.f, Shader.TileMode.CLAMP);
                }
            }
            shader = this.h;
        }
        paint.setShader(shader);
    }

    public boolean getIsFullyTransparent() {
        if (this.c == 0) {
            return true;
        }
        if (this.e == null) {
            return Color.alpha(this.d) == 0;
        }
        int i = 0;
        while (true) {
            int[] iArr = this.e;
            if (i >= iArr.length) {
                return true;
            }
            if (Color.alpha(iArr[i]) != 0) {
                return false;
            }
            i++;
        }
    }

    public boolean getIsSolid() {
        if (this.b) {
            boolean z = true;
            if (this.e == null) {
                if (this.c == 0 || Color.alpha(this.d) != 255) {
                    z = false;
                    break;
                }
            } else {
                int i = 0;
                while (true) {
                    int[] iArr = this.e;
                    if (i >= iArr.length) {
                        break;
                    }
                    if (Color.alpha(iArr[i]) != 255) {
                        z = false;
                        break;
                    }
                    i++;
                }
            }
            this.a = z;
            this.b = false;
        }
        return this.a;
    }

    public int getPaintType() {
        return this.c;
    }

    public void setStyle(int i, int i2, int[] iArr, float[] fArr, float[] fArr2) {
        this.c = i;
        this.d = i2;
        this.e = iArr;
        this.f = fArr;
        this.g = fArr2;
        this.h = null;
        this.b = true;
    }
}
