package com.google.android.material.progressindicator;

import android.util.Property;
import android.view.animation.Interpolator;
import androidx.interpolator.view.animation.FastOutSlowInInterpolator;
import defpackage.cs0;
import defpackage.ds0;
import defpackage.e10;
import defpackage.qf;
import defpackage.um;
import defpackage.xa;
import defpackage.y23;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class b extends Property {
    public final /* synthetic */ byte a;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ b(Class cls, String str, byte b) {
        super(cls, str);
        this.a = b;
    }

    @Override // android.util.Property
    public final Object get(Object obj) {
        switch (this.a) {
            case 0:
                return Float.valueOf(((um) obj).f);
            case 1:
                return Float.valueOf(((cs0) obj).f);
            default:
                return Float.valueOf(((ds0) obj).g);
        }
    }

    @Override // android.util.Property
    public final void set(Object obj, Object obj2) {
        switch (this.a) {
            case 0:
                um umVar = (um) obj;
                float fFloatValue = ((Float) obj2).floatValue();
                umVar.f = fFloatValue;
                int i = (int) (fFloatValue * 5400.0f);
                FastOutSlowInInterpolator fastOutSlowInInterpolator = umVar.c;
                e10 e10Var = umVar.activeIndicators.get(0);
                float f = umVar.f * 1520.0f;
                e10Var.a = (-20.0f) + f;
                e10Var.b = f;
                for (int i2 = 0; i2 < 4; i2++) {
                    e10Var.b = (fastOutSlowInInterpolator.getInterpolation(c.b(i, um.i[i2], 667)) * 250.0f) + e10Var.b;
                    e10Var.a = (fastOutSlowInInterpolator.getInterpolation(c.b(i, um.j[i2], 667)) * 250.0f) + e10Var.a;
                }
                float f2 = e10Var.a;
                float f3 = e10Var.b;
                e10Var.a = (((f3 - f2) * umVar.g) + f2) / 360.0f;
                e10Var.b = f3 / 360.0f;
                for (int i3 = 0; i3 < 4; i3++) {
                    float fB = c.b(i, um.k[i3], 333);
                    if (fB >= qf.HUE_RED && fB <= 1.0f) {
                        int i4 = i3 + umVar.e;
                        int[] iArr = umVar.d.indicatorColors;
                        int length = i4 % iArr.length;
                        int length2 = (length + 1) % iArr.length;
                        int i5 = iArr[length];
                        int i6 = iArr[length2];
                        umVar.activeIndicators.get(0).c = xa.a(fastOutSlowInInterpolator.getInterpolation(fB), Integer.valueOf(i5), Integer.valueOf(i6)).intValue();
                        umVar.drawable.invalidateSelf();
                    }
                    break;
                }
                umVar.drawable.invalidateSelf();
                break;
            case 1:
                cs0 cs0Var = (cs0) obj;
                float fFloatValue2 = ((Float) obj2).floatValue();
                cs0Var.f = fFloatValue2;
                cs0Var.activeIndicators.get(0).a = qf.HUE_RED;
                float fB2 = c.b((int) (fFloatValue2 * 333.0f), 0, 667);
                e10 e10Var2 = cs0Var.activeIndicators.get(0);
                e10 e10Var3 = cs0Var.activeIndicators.get(1);
                FastOutSlowInInterpolator fastOutSlowInInterpolator2 = cs0Var.b;
                float interpolation = fastOutSlowInInterpolator2.getInterpolation(fB2);
                e10Var3.a = interpolation;
                e10Var2.b = interpolation;
                e10 e10Var4 = cs0Var.activeIndicators.get(1);
                e10 e10Var5 = cs0Var.activeIndicators.get(2);
                float interpolation2 = fastOutSlowInInterpolator2.getInterpolation(fB2 + 0.49925038f);
                e10Var5.a = interpolation2;
                e10Var4.b = interpolation2;
                cs0Var.activeIndicators.get(2).b = 1.0f;
                if (cs0Var.e && cs0Var.activeIndicators.get(1).b < 1.0f) {
                    cs0Var.activeIndicators.get(2).c = cs0Var.activeIndicators.get(1).c;
                    cs0Var.activeIndicators.get(1).c = cs0Var.activeIndicators.get(0).c;
                    cs0Var.activeIndicators.get(0).c = cs0Var.c.indicatorColors[cs0Var.d];
                    cs0Var.e = false;
                }
                cs0Var.drawable.invalidateSelf();
                break;
            default:
                ds0 ds0Var = (ds0) obj;
                float fFloatValue3 = ((Float) obj2).floatValue();
                ds0Var.g = fFloatValue3;
                int i7 = (int) (fFloatValue3 * 1800.0f);
                Interpolator[] interpolatorArr = ds0Var.c;
                for (int i8 = 0; i8 < ds0Var.activeIndicators.size(); i8++) {
                    e10 e10Var6 = ds0Var.activeIndicators.get(i8);
                    int[] iArr2 = ds0.j;
                    int i9 = i8 * 2;
                    int i10 = iArr2[i9];
                    int[] iArr3 = ds0.i;
                    e10Var6.a = y23.h(interpolatorArr[i9].getInterpolation(c.b(i7, i10, iArr3[i9])), qf.HUE_RED, 1.0f);
                    int i11 = i9 + 1;
                    e10Var6.b = y23.h(interpolatorArr[i11].getInterpolation(c.b(i7, iArr2[i11], iArr3[i11])), qf.HUE_RED, 1.0f);
                }
                if (ds0Var.f) {
                    Iterator<e10> it = ds0Var.activeIndicators.iterator();
                    while (it.hasNext()) {
                        it.next().c = ds0Var.d.indicatorColors[ds0Var.e];
                    }
                    ds0Var.f = false;
                }
                ds0Var.drawable.invalidateSelf();
                break;
        }
    }
}
