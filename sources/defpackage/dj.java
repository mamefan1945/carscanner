package defpackage;

import android.graphics.Typeface;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class dj extends l12 {
    public final Typeface a;
    public final io b;
    public boolean c;

    public dj(io ioVar, Typeface typeface) {
        this.a = typeface;
        this.b = ioVar;
    }

    @Override // defpackage.l12
    public final void a(int i) {
        if (this.c) {
            return;
        }
        this.b.a(this.a);
    }

    @Override // defpackage.l12
    public final void b(Typeface typeface, boolean z) {
        if (this.c) {
            return;
        }
        this.b.a(typeface);
    }
}
