package defpackage;

import android.content.res.Configuration;
import androidx.window.layout.WindowLayoutInfo;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ea1 {
    public final ug a;
    public final WindowLayoutInfo b;
    public final Configuration c;
    public final float d;

    public ea1(ug ugVar, WindowLayoutInfo windowLayoutInfo, Configuration configuration, float f) {
        this.a = ugVar;
        this.b = windowLayoutInfo;
        this.c = configuration;
        this.d = f;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof ea1)) {
            return false;
        }
        ea1 ea1Var = (ea1) obj;
        return this.a.equals(ea1Var.a) && this.b.equals(ea1Var.b) && this.c.equals((Object) ea1Var.c) && Float.compare(this.d, ea1Var.d) == 0;
    }

    public final int hashCode() {
        return Float.floatToIntBits(this.d) + ((this.c.hashCode() + ((this.b.a.hashCode() + (this.a.hashCode() * 31)) * 31)) * 31);
    }

    public final String toString() {
        return "ParentContainerInfo(windowBounds=" + this.a + ", windowLayoutInfo=" + this.b + ", configuration=" + this.c + ", density=" + this.d + ')';
    }
}
