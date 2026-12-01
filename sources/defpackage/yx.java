package defpackage;

import java.util.Iterator;
import kotlin.jvm.functions.Function2;
import kotlin.jvm.internal.markers.KMappedMarker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class yx implements Iterator, KMappedMarker {
    public int a = -1;
    public int b;
    public int c;
    public dm0 d;
    public final /* synthetic */ zx e;

    public yx(zx zxVar) {
        this.e = zxVar;
        int length = ((CharSequence) zxVar.b).length();
        if (length < 0) {
            jj1.h(b2.k(length, "Cannot coerce value to an empty range: maximum ", " is less than minimum 0."));
            throw null;
        }
        length = length >= 0 ? 0 : length;
        this.b = length;
        this.c = length;
    }

    public final void b() {
        zx zxVar = this.e;
        CharSequence charSequence = (CharSequence) zxVar.b;
        int i = this.c;
        if (i < 0) {
            this.a = 0;
            this.d = null;
            return;
        }
        if (i > charSequence.length()) {
            int i2 = this.b;
            charSequence.getClass();
            this.d = new dm0(i2, charSequence.length() - 1, 1);
            this.c = -1;
        } else {
            z91 z91Var = (z91) ((Function2) zxVar.c).invoke(charSequence, Integer.valueOf(this.c));
            if (z91Var == null) {
                int i3 = this.b;
                charSequence.getClass();
                this.d = new dm0(i3, charSequence.length() - 1, 1);
                this.c = -1;
            } else {
                int iIntValue = ((Number) z91Var.a).intValue();
                int iIntValue2 = ((Number) z91Var.b).intValue();
                this.d = wm3.l(this.b, iIntValue);
                int i4 = iIntValue + iIntValue2;
                this.b = i4;
                this.c = i4 + (iIntValue2 == 0 ? 1 : 0);
            }
        }
        this.a = 1;
    }

    @Override // java.util.Iterator
    public final boolean hasNext() {
        if (this.a == -1) {
            b();
        }
        return this.a == 1;
    }

    @Override // java.util.Iterator
    public final Object next() {
        if (this.a == -1) {
            b();
        }
        if (this.a == 0) {
            kq0.p();
            return null;
        }
        dm0 dm0Var = this.d;
        dm0Var.getClass();
        this.d = null;
        this.a = -1;
        return dm0Var;
    }

    @Override // java.util.Iterator
    public final void remove() {
        throw new UnsupportedOperationException("Operation is not supported for read-only collection");
    }
}
