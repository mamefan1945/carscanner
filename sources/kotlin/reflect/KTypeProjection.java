package kotlin.reflect;

import defpackage.im0;
import defpackage.p5;
import defpackage.rp0;
import defpackage.tp;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class KTypeProjection {
    public static final Companion Companion = new Companion(0);
    public static final KTypeProjection star = new KTypeProjection(null, null);
    public final KVariance a;
    public final KType b;

    public KTypeProjection(KVariance kVariance, KType kType) {
        String str;
        this.a = kVariance;
        this.b = kType;
        if ((kVariance == null) == (kType == null)) {
            return;
        }
        if (kVariance == null) {
            str = "Star projection must have no type specified.";
        } else {
            str = "The projection variance " + kVariance + " requires type to be specified.";
        }
        p5.i(str);
        throw null;
    }

    public static final KTypeProjection contravariant(KType kType) {
        return Companion.contravariant(kType);
    }

    public static final KTypeProjection covariant(KType kType) {
        return Companion.covariant(kType);
    }

    public static final KTypeProjection invariant(KType kType) {
        return Companion.invariant(kType);
    }

    public final KVariance component1() {
        return this.a;
    }

    public final KType component2() {
        return this.b;
    }

    public final KTypeProjection copy(KVariance kVariance, KType kType) {
        return new KTypeProjection(kVariance, kType);
    }

    public final boolean equals(Object obj) {
        if (this == obj) {
            return true;
        }
        if (!(obj instanceof KTypeProjection)) {
            return false;
        }
        KTypeProjection kTypeProjection = (KTypeProjection) obj;
        return this.a == kTypeProjection.a && im0.c(this.b, kTypeProjection.b);
    }

    public final KType getType() {
        return this.b;
    }

    public final KVariance getVariance() {
        return this.a;
    }

    public final int hashCode() {
        KVariance kVariance = this.a;
        int iHashCode = (kVariance == null ? 0 : kVariance.hashCode()) * 31;
        KType kType = this.b;
        return iHashCode + (kType != null ? kType.hashCode() : 0);
    }

    public final String toString() {
        KVariance kVariance = this.a;
        int i = kVariance == null ? -1 : rp0.$EnumSwitchMapping$0[kVariance.ordinal()];
        if (i == -1) {
            return "*";
        }
        KType kType = this.b;
        if (i == 1) {
            return String.valueOf(kType);
        }
        if (i == 2) {
            return "in " + kType;
        }
        if (i != 3) {
            throw new tp();
        }
        return "out " + kType;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Companion {
        public /* synthetic */ Companion(int i) {
            this();
        }

        public final KTypeProjection contravariant(KType kType) {
            kType.getClass();
            return new KTypeProjection(KVariance.IN, kType);
        }

        public final KTypeProjection covariant(KType kType) {
            kType.getClass();
            return new KTypeProjection(KVariance.OUT, kType);
        }

        public final KTypeProjection getSTAR() {
            return KTypeProjection.star;
        }

        public final KTypeProjection invariant(KType kType) {
            kType.getClass();
            return new KTypeProjection(KVariance.INVARIANT, kType);
        }

        private Companion() {
        }
    }
}
