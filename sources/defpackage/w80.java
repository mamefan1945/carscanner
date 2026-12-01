package defpackage;

import androidx.lifecycle.LifecycleObserver;
import androidx.lifecycle.o;
import java.util.Map;
import kotlin.jvm.internal.markers.KMappedMarker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class w80 implements Map.Entry, KMappedMarker {
    public final LifecycleObserver a;
    public final o b;
    public w80 c;
    public w80 d;
    public boolean e;

    public w80(LifecycleObserver lifecycleObserver, o oVar) {
        this.a = lifecycleObserver;
        this.b = oVar;
    }

    @Override // java.util.Map.Entry
    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (obj instanceof w80) {
            w80 w80Var = (w80) obj;
            return this.a.equals(w80Var.a) && this.b == w80Var.b;
        }
        return false;
    }

    @Override // java.util.Map.Entry
    public final Object getKey() {
        return this.a;
    }

    @Override // java.util.Map.Entry
    public final Object getValue() {
        return this.b;
    }

    @Override // java.util.Map.Entry
    public final int hashCode() {
        return this.b.hashCode() + (this.a.hashCode() * 31);
    }

    @Override // java.util.Map.Entry
    public final Object setValue(Object obj) {
        throw new UnsupportedOperationException("Operation is not supported for read-only collection");
    }

    public final String toString() {
        return "Entry(key=" + this.a + ", value=" + this.b + ")";
    }
}
