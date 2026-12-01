package defpackage;

import java.util.Iterator;
import kotlin.jvm.internal.markers.KMappedMarker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class eb implements Iterator, KMappedMarker {
    public int a;
    public int b;
    public boolean c;
    public final /* synthetic */ byte d;
    public final /* synthetic */ Object e;

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public eb(ib ibVar, byte b) {
        this(ibVar.c);
        this.d = b;
        switch (b) {
            case 1:
                this.e = ibVar;
                this(ibVar.c);
                break;
            default:
                this.e = ibVar;
                break;
        }
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        return this.b < this.a;
    }

    @Override // java.util.Iterator
    public final Object next() {
        Object objF;
        if (!hasNext()) {
            kq0.p();
            return null;
        }
        int i = this.b;
        byte b = this.d;
        Object obj = this.e;
        switch (b) {
            case 0:
                objF = ((ib) obj).f(i);
                break;
            case 1:
                objF = ((ib) obj).h(i);
                break;
            default:
                objF = ((jb) obj).b[i];
                break;
        }
        this.b++;
        this.c = true;
        return objF;
    }

    @Override // java.util.Iterator
    public final void remove() {
        if (!this.c) {
            my1.k("Call next() before removing an element.");
            return;
        }
        int i = this.b - 1;
        this.b = i;
        byte b = this.d;
        Object obj = this.e;
        switch (b) {
            case 0:
                ((ib) obj).g(i);
                break;
            case 1:
                ((ib) obj).g(i);
                break;
            default:
                ((jb) obj).d(i);
                break;
        }
        this.a--;
        this.c = false;
    }

    /* JADX WARN: 'this' call moved to the top of the method (can break code semantics) */
    public eb(jb jbVar) {
        this(jbVar.c);
        this.d = (byte) 2;
        this.e = jbVar;
    }

    public eb(int i) {
        this.a = i;
    }
}
