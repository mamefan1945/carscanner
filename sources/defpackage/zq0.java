package defpackage;

import com.bumptech.glide.load.model.LazyHeaderFactory;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zq0 implements LazyHeaderFactory {
    public final String a;

    public zq0(String str) {
        this.a = str;
    }

    @Override // com.bumptech.glide.load.model.LazyHeaderFactory
    public final String a() {
        return this.a;
    }

    public final boolean equals(Object obj) {
        if (obj instanceof zq0) {
            return this.a.equals(((zq0) obj).a);
        }
        return false;
    }

    public final int hashCode() {
        return this.a.hashCode();
    }

    public final String toString() {
        return b2.s(new StringBuilder("StringHeaderFactory{value='"), this.a, "'}");
    }
}
