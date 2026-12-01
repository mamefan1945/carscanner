package androidx.lifecycle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l {
    public static Lifecycle.Event a(Lifecycle.State state) {
        state.getClass();
        int i = k.$EnumSwitchMapping$0[state.ordinal()];
        if (i == 1) {
            return Lifecycle.Event.ON_DESTROY;
        }
        if (i == 2) {
            return Lifecycle.Event.ON_STOP;
        }
        if (i != 3) {
            return null;
        }
        return Lifecycle.Event.ON_PAUSE;
    }

    public static Lifecycle.Event b(Lifecycle.State state) {
        state.getClass();
        int i = k.$EnumSwitchMapping$0[state.ordinal()];
        if (i == 1) {
            return Lifecycle.Event.ON_START;
        }
        if (i == 2) {
            return Lifecycle.Event.ON_RESUME;
        }
        if (i != 5) {
            return null;
        }
        return Lifecycle.Event.ON_CREATE;
    }
}
