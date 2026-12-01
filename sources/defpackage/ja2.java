package defpackage;

import android.graphics.Matrix;
import android.graphics.Paint;
import androidx.vectordrawable.graphics.drawable.d;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ja2 extends ka2 {
    public final Matrix a;
    public final ArrayList b;
    public float c;
    public float d;
    public float e;
    public float f;
    public float g;
    public float h;
    public float i;
    public final Matrix j;
    public String k;

    public ja2(ja2 ja2Var, ib ibVar) {
        d ha2Var;
        this.a = new Matrix();
        this.b = new ArrayList();
        this.c = qf.HUE_RED;
        this.d = qf.HUE_RED;
        this.e = qf.HUE_RED;
        this.f = 1.0f;
        this.g = 1.0f;
        this.h = qf.HUE_RED;
        this.i = qf.HUE_RED;
        Matrix matrix = new Matrix();
        this.j = matrix;
        this.k = null;
        this.c = ja2Var.c;
        this.d = ja2Var.d;
        this.e = ja2Var.e;
        this.f = ja2Var.f;
        this.g = ja2Var.g;
        this.h = ja2Var.h;
        this.i = ja2Var.i;
        String str = ja2Var.k;
        this.k = str;
        if (str != null) {
            ibVar.put(str, this);
        }
        matrix.set(ja2Var.j);
        ArrayList arrayList = ja2Var.b;
        for (int i = 0; i < arrayList.size(); i++) {
            Object obj = arrayList.get(i);
            if (obj instanceof ja2) {
                this.b.add(new ja2((ja2) obj, ibVar));
            } else {
                if (obj instanceof ia2) {
                    ia2 ia2Var = (ia2) obj;
                    ia2 ia2Var2 = new ia2(ia2Var);
                    ia2Var2.d = qf.HUE_RED;
                    ia2Var2.f = 1.0f;
                    ia2Var2.g = 1.0f;
                    ia2Var2.h = qf.HUE_RED;
                    ia2Var2.i = 1.0f;
                    ia2Var2.j = qf.HUE_RED;
                    ia2Var2.k = Paint.Cap.BUTT;
                    ia2Var2.l = Paint.Join.MITER;
                    ia2Var2.m = 4.0f;
                    ia2Var2.c = ia2Var.c;
                    ia2Var2.d = ia2Var.d;
                    ia2Var2.f = ia2Var.f;
                    ia2Var2.e = ia2Var.e;
                    ia2Var2.b = ia2Var.b;
                    ia2Var2.g = ia2Var.g;
                    ia2Var2.h = ia2Var.h;
                    ia2Var2.i = ia2Var.i;
                    ia2Var2.j = ia2Var.j;
                    ia2Var2.k = ia2Var.k;
                    ia2Var2.l = ia2Var.l;
                    ia2Var2.m = ia2Var.m;
                    ha2Var = ia2Var2;
                } else {
                    if (!(obj instanceof ha2)) {
                        my1.k("Unknown object in the tree!");
                        throw null;
                    }
                    ha2Var = new ha2((ha2) obj);
                }
                this.b.add(ha2Var);
                Object obj2 = ha2Var.a;
                if (obj2 != null) {
                    ibVar.put(obj2, ha2Var);
                }
            }
        }
    }

    @Override // defpackage.ka2
    public final boolean a() {
        int i = 0;
        while (true) {
            ArrayList arrayList = this.b;
            if (i >= arrayList.size()) {
                return false;
            }
            if (((ka2) arrayList.get(i)).a()) {
                return true;
            }
            i++;
        }
    }

    @Override // defpackage.ka2
    public final boolean b(int[] iArr) {
        int i = 0;
        boolean zB = false;
        while (true) {
            ArrayList arrayList = this.b;
            if (i >= arrayList.size()) {
                return zB;
            }
            zB |= ((ka2) arrayList.get(i)).b(iArr);
            i++;
        }
    }

    public final void c() {
        Matrix matrix = this.j;
        matrix.reset();
        matrix.postTranslate(-this.d, -this.e);
        matrix.postScale(this.f, this.g);
        matrix.postRotate(this.c, qf.HUE_RED, qf.HUE_RED);
        matrix.postTranslate(this.h + this.d, this.i + this.e);
    }

    public String getGroupName() {
        return this.k;
    }

    public Matrix getLocalMatrix() {
        return this.j;
    }

    public float getPivotX() {
        return this.d;
    }

    public float getPivotY() {
        return this.e;
    }

    public float getRotation() {
        return this.c;
    }

    public float getScaleX() {
        return this.f;
    }

    public float getScaleY() {
        return this.g;
    }

    public float getTranslateX() {
        return this.h;
    }

    public float getTranslateY() {
        return this.i;
    }

    public void setPivotX(float f) {
        if (f != this.d) {
            this.d = f;
            c();
        }
    }

    public void setPivotY(float f) {
        if (f != this.e) {
            this.e = f;
            c();
        }
    }

    public void setRotation(float f) {
        if (f != this.c) {
            this.c = f;
            c();
        }
    }

    public void setScaleX(float f) {
        if (f != this.f) {
            this.f = f;
            c();
        }
    }

    public void setScaleY(float f) {
        if (f != this.g) {
            this.g = f;
            c();
        }
    }

    public void setTranslateX(float f) {
        if (f != this.h) {
            this.h = f;
            c();
        }
    }

    public void setTranslateY(float f) {
        if (f != this.i) {
            this.i = f;
            c();
        }
    }

    public ja2() {
        this.a = new Matrix();
        this.b = new ArrayList();
        this.c = qf.HUE_RED;
        this.d = qf.HUE_RED;
        this.e = qf.HUE_RED;
        this.f = 1.0f;
        this.g = 1.0f;
        this.h = qf.HUE_RED;
        this.i = qf.HUE_RED;
        this.j = new Matrix();
        this.k = null;
    }
}
