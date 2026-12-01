package defpackage;

import androidx.fragment.app.Fragment;
import androidx.lifecycle.Lifecycle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vd0 {
    public int a;
    public Fragment b;
    public boolean c = false;
    public int d;
    public int e;
    public int f;
    public int g;
    public Lifecycle.State h;
    public Lifecycle.State i;

    public vd0(int i, Fragment fragment) {
        this.a = i;
        this.b = fragment;
        Lifecycle.State state = Lifecycle.State.RESUMED;
        this.h = state;
        this.i = state;
    }

    public vd0(Fragment fragment, int i, int i2) {
        this.a = i;
        this.b = fragment;
        Lifecycle.State state = Lifecycle.State.RESUMED;
        this.h = state;
        this.i = state;
    }
}
