package androidx.work.impl.constraints;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ConstraintsState {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ConstraintsMet extends ConstraintsState {
        public static final ConstraintsMet INSTANCE = new ConstraintsMet();

        private ConstraintsMet() {
            super(0);
        }
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class ConstraintsNotMet extends ConstraintsState {
        public final int a;

        public ConstraintsNotMet(int i) {
            super(0);
            this.a = i;
        }

        public final int component1() {
            return this.a;
        }

        public final ConstraintsNotMet copy(int i) {
            return new ConstraintsNotMet(i);
        }

        public final boolean equals(Object obj) {
            if (this == obj) {
                return true;
            }
            return (obj instanceof ConstraintsNotMet) && this.a == ((ConstraintsNotMet) obj).a;
        }

        public final int getReason() {
            return this.a;
        }

        public final int hashCode() {
            return this.a;
        }

        public final String toString() {
            return "ConstraintsNotMet(reason=" + this.a + ')';
        }
    }

    public /* synthetic */ ConstraintsState(int i) {
        this();
    }

    private ConstraintsState() {
    }
}
