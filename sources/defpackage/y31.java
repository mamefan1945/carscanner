package defpackage;

import androidx.collection.SparseArrayCompat;
import androidx.navigation.NavDestination;
import java.util.Iterator;
import kotlin.jvm.internal.markers.KMappedMarker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class y31 implements Iterator, KMappedMarker {
    public int a = -1;
    public boolean b;
    public final /* synthetic */ z31 c;

    public y31(z31 z31Var) {
        this.c = z31Var;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        return this.a + 1 < this.c.b.size();
    }

    @Override // java.util.Iterator
    public final Object next() {
        if (!hasNext()) {
            kq0.p();
            return null;
        }
        this.b = true;
        SparseArrayCompat sparseArrayCompat = this.c.b;
        int i = this.a + 1;
        this.a = i;
        return (NavDestination) sparseArrayCompat.valueAt(i);
    }

    @Override // java.util.Iterator
    public final void remove() {
        if (!this.b) {
            my1.k("You must call next() before you can remove an element");
            return;
        }
        SparseArrayCompat sparseArrayCompat = this.c.b;
        ((NavDestination) sparseArrayCompat.valueAt(this.a)).setParent(null);
        sparseArrayCompat.removeAt(this.a);
        this.a--;
        this.b = false;
    }
}
