package androidx.emoji2.text.flatbuffer;

import defpackage.zi1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends d {
    public final int e;

    static {
        new c(FlexBuffers.a, 1, 1, 1);
    }

    public c(zi1 zi1Var, int i, int i2, int i3) {
        super(zi1Var, i, i2);
        this.e = i3;
    }

    @Override // androidx.emoji2.text.flatbuffer.d
    public final FlexBuffers.Reference b(int i) {
        if (i >= this.size) {
            return FlexBuffers.Reference.f;
        }
        return new FlexBuffers.Reference(this.a, (i * this.c) + this.b, this.c, 1, this.e);
    }
}
