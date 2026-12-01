package defpackage;

import com.google.android.material.floatingactionbutton.FloatingActionButton;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y90 {
    public final gg a;
    public final /* synthetic */ FloatingActionButton b;

    public y90(FloatingActionButton floatingActionButton, gg ggVar) {
        this.b = floatingActionButton;
        this.a = ggVar;
    }

    public final boolean equals(Object obj) {
        return (obj instanceof y90) && ((y90) obj).a.equals(this.a);
    }

    public final int hashCode() {
        return this.a.hashCode();
    }
}
