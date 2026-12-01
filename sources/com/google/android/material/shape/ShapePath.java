package com.google.android.material.shape;

import android.graphics.Matrix;
import android.graphics.Path;
import defpackage.qf;
import defpackage.rt1;
import defpackage.st1;
import defpackage.tt1;
import defpackage.ut1;
import defpackage.vt1;
import defpackage.wt1;
import defpackage.xt1;
import defpackage.yt1;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ShapePath {
    protected static final float ANGLE_LEFT = 180.0f;
    public final ArrayList a = new ArrayList();
    public final ArrayList b = new ArrayList();
    public boolean c;

    @Deprecated
    public float currentShadowAngle;

    @Deprecated
    public float endShadowAngle;

    @Deprecated
    public float endX;

    @Deprecated
    public float endY;

    @Deprecated
    public float startX;

    @Deprecated
    public float startY;

    public ShapePath() {
        reset(qf.HUE_RED, qf.HUE_RED);
    }

    public final void a(float f) {
        float f2 = this.currentShadowAngle;
        if (f2 == f) {
            return;
        }
        float f3 = ((f - f2) + 360.0f) % 360.0f;
        if (f3 > 180.0f) {
            return;
        }
        float f4 = this.endX;
        float f5 = this.endY;
        ut1 ut1Var = new ut1(f4, f5, f4, f5);
        ut1Var.startAngle = this.currentShadowAngle;
        ut1Var.sweepAngle = f3;
        this.b.add(new rt1(ut1Var));
        this.currentShadowAngle = f;
    }

    public void addArc(float f, float f2, float f3, float f4, float f5, float f6) {
        ut1 ut1Var = new ut1(f, f2, f3, f4);
        ut1Var.startAngle = f5;
        ut1Var.sweepAngle = f6;
        this.a.add(ut1Var);
        rt1 rt1Var = new rt1(ut1Var);
        float f7 = f5 + f6;
        boolean z = f6 < qf.HUE_RED;
        if (z) {
            f5 = (f5 + 180.0f) % 360.0f;
        }
        float f8 = z ? (180.0f + f7) % 360.0f : f7;
        a(f5);
        this.b.add(rt1Var);
        this.currentShadowAngle = f8;
        double d = f7;
        this.endX = (((f3 - f) / 2.0f) * ((float) Math.cos(Math.toRadians(d)))) + ((f + f3) * 0.5f);
        this.endY = (((f4 - f2) / 2.0f) * ((float) Math.sin(Math.toRadians(d)))) + ((f2 + f4) * 0.5f);
    }

    public void applyToPath(Matrix matrix, Path path) {
        ArrayList arrayList = this.a;
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            ((xt1) arrayList.get(i)).a(matrix, path);
        }
    }

    public void cubicToPoint(float f, float f2, float f3, float f4, float f5, float f6) {
        vt1 vt1Var = new vt1();
        vt1Var.a = f;
        vt1Var.b = f2;
        vt1Var.c = f3;
        vt1Var.d = f4;
        vt1Var.e = f5;
        vt1Var.f = f6;
        this.a.add(vt1Var);
        this.c = true;
        this.endX = f5;
        this.endY = f6;
    }

    public void lineTo(float f, float f2, float f3, float f4) {
        if ((Math.abs(f - this.endX) < 0.001f && Math.abs(f2 - this.endY) < 0.001f) || (Math.abs(f - f3) < 0.001f && Math.abs(f2 - f4) < 0.001f)) {
            lineTo(f3, f4);
            return;
        }
        wt1 wt1Var = new wt1();
        wt1Var.a = f;
        wt1Var.b = f2;
        ArrayList arrayList = this.a;
        arrayList.add(wt1Var);
        wt1 wt1Var2 = new wt1();
        wt1Var2.a = f3;
        wt1Var2.b = f4;
        arrayList.add(wt1Var2);
        st1 st1Var = new st1(wt1Var, wt1Var2, this.endX, this.endY);
        float fB = ((st1Var.b() - st1Var.c()) + 360.0f) % 360.0f;
        if (fB > 180.0f) {
            fB -= 360.0f;
        }
        if (fB > qf.HUE_RED) {
            lineTo(f, f2);
            lineTo(f3, f4);
            return;
        }
        float fC = st1Var.c() + 270.0f;
        float fB2 = st1Var.b() + 270.0f;
        a(fC);
        this.b.add(st1Var);
        this.currentShadowAngle = fB2;
        this.endX = f3;
        this.endY = f4;
    }

    public void quadToPoint(float f, float f2, float f3, float f4) {
        yt1 yt1Var = new yt1();
        yt1Var.controlX = f;
        yt1Var.controlY = f2;
        yt1Var.endX = f3;
        yt1Var.endY = f4;
        this.a.add(yt1Var);
        this.c = true;
        this.endX = f3;
        this.endY = f4;
    }

    public void reset(float f, float f2, float f3, float f4) {
        this.startX = f;
        this.startY = f2;
        this.endX = f;
        this.endY = f2;
        this.currentShadowAngle = f3;
        this.endShadowAngle = (f3 + f4) % 360.0f;
        this.a.clear();
        this.b.clear();
        this.c = false;
    }

    public ShapePath(float f, float f2) {
        reset(f, f2);
    }

    public void reset(float f, float f2) {
        reset(f, f2, 270.0f, qf.HUE_RED);
    }

    public void lineTo(float f, float f2) {
        wt1 wt1Var = new wt1();
        wt1Var.a = f;
        wt1Var.b = f2;
        this.a.add(wt1Var);
        tt1 tt1Var = new tt1(wt1Var, this.endX, this.endY);
        float fB = tt1Var.b() + 270.0f;
        float fB2 = tt1Var.b() + 270.0f;
        a(fB);
        this.b.add(tt1Var);
        this.currentShadowAngle = fB2;
        this.endX = f;
        this.endY = f2;
    }
}
