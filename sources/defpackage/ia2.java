package defpackage;

import android.content.res.ColorStateList;
import android.graphics.Paint;
import androidx.vectordrawable.graphics.drawable.d;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ia2 extends d {
    public up c;
    public float d;
    public up e;
    public float f;
    public float g;
    public float h;
    public float i;
    public float j;
    public Paint.Cap k;
    public Paint.Join l;
    public float m;

    @Override // defpackage.ka2
    public final boolean a() {
        return this.e.b() || this.c.b();
    }

    /* JADX WARN: Code duplicated, block: B:13:0x0036  */
    /* JADX WARN: Code duplicated, block: B:7:0x001c  */
    @Override // defpackage.ka2
    public final boolean b(int[] iArr) {
        boolean z;
        up upVar = this.e;
        boolean z2 = true;
        if (upVar.b()) {
            ColorStateList colorStateList = upVar.b;
            int colorForState = colorStateList.getColorForState(iArr, colorStateList.getDefaultColor());
            if (colorForState != upVar.c) {
                upVar.c = colorForState;
                z = true;
            } else {
                z = false;
            }
        } else {
            z = false;
        }
        up upVar2 = this.c;
        if (upVar2.b()) {
            ColorStateList colorStateList2 = upVar2.b;
            int colorForState2 = colorStateList2.getColorForState(iArr, colorStateList2.getDefaultColor());
            if (colorForState2 != upVar2.c) {
                upVar2.c = colorForState2;
            } else {
                z2 = false;
            }
        } else {
            z2 = false;
        }
        return z | z2;
    }

    public float getFillAlpha() {
        return this.g;
    }

    public int getFillColor() {
        return this.e.c;
    }

    public float getStrokeAlpha() {
        return this.f;
    }

    public int getStrokeColor() {
        return this.c.c;
    }

    public float getStrokeWidth() {
        return this.d;
    }

    public float getTrimPathEnd() {
        return this.i;
    }

    public float getTrimPathOffset() {
        return this.j;
    }

    public float getTrimPathStart() {
        return this.h;
    }

    public void setFillAlpha(float f) {
        this.g = f;
    }

    public void setFillColor(int i) {
        this.e.c = i;
    }

    public void setStrokeAlpha(float f) {
        this.f = f;
    }

    public void setStrokeColor(int i) {
        this.c.c = i;
    }

    public void setStrokeWidth(float f) {
        this.d = f;
    }

    public void setTrimPathEnd(float f) {
        this.i = f;
    }

    public void setTrimPathOffset(float f) {
        this.j = f;
    }

    public void setTrimPathStart(float f) {
        this.h = f;
    }
}
