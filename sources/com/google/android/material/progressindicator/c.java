package com.google.android.material.progressindicator;

import androidx.vectordrawable.graphics.drawable.Animatable2Compat;
import defpackage.e10;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class c {
    protected final List<e10> activeIndicators = new ArrayList();
    protected d drawable;

    public c(int i) {
        for (int i2 = 0; i2 < i; i2++) {
            this.activeIndicators.add(new e10());
        }
    }

    public static float b(int i, int i2, int i3) {
        return (i - i2) / i3;
    }

    public abstract void a();

    public abstract void c();

    public abstract void f();

    public void e() {
    }

    public void g() {
    }

    public void d(Animatable2Compat.AnimationCallback animationCallback) {
    }
}
