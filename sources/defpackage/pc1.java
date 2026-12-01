package defpackage;

import androidx.core.util.Predicate;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class pc1 implements Predicate {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Predicate b;
    public final /* synthetic */ Predicate c;

    public /* synthetic */ pc1(Predicate predicate, Predicate predicate2, byte b) {
        this.a = b;
        this.b = predicate;
        this.c = predicate2;
    }

    @Override // androidx.core.util.Predicate
    public final Predicate and(Predicate predicate) {
        byte b = 1;
        switch (this.a) {
            case 0:
                Objects.requireNonNull(predicate);
                break;
            default:
                Objects.requireNonNull(predicate);
                break;
        }
        return new pc1(this, predicate, b);
    }

    @Override // androidx.core.util.Predicate
    public final Predicate negate() {
        switch (this.a) {
            case 0:
                break;
        }
        return new o2(this, (byte) 13);
    }

    @Override // androidx.core.util.Predicate
    public final Predicate or(Predicate predicate) {
        byte b = 0;
        switch (this.a) {
            case 0:
                Objects.requireNonNull(predicate);
                break;
            default:
                Objects.requireNonNull(predicate);
                break;
        }
        return new pc1(this, predicate, b);
    }

    @Override // androidx.core.util.Predicate
    public final boolean test(Object obj) {
        byte b = this.a;
        Predicate predicate = this.c;
        Predicate predicate2 = this.b;
        switch (b) {
            case 0:
                return predicate2.test(obj) || predicate.test(obj);
            default:
                return predicate2.test(obj) && predicate.test(obj);
        }
    }
}
