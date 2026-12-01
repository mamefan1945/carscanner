package defpackage;

import android.graphics.Path;
import android.view.DisplayShape;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xz implements yz {
    public final DisplayShape a;

    public xz(DisplayShape displayShape) {
        this.a = displayShape;
    }

    @Override // defpackage.yz
    public final DisplayShape a() {
        return this.a;
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof xz) {
            return this.a.equals(((xz) obj).a);
        }
        return false;
    }

    @Override // defpackage.yz
    public final Path getPath() {
        return this.a.getPath();
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public final String toString() {
        return "DisplayShapeCompat{mPlatformDisplayShape=" + this.a + '}';
    }
}
