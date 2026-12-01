package com.google.android.gms.ads.initialization;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface AdapterStatus {

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class State {
        public static final State NOT_READY;
        public static final State READY;
        public static final /* synthetic */ State[] a;

        static {
            State state = new State("NOT_READY", 0);
            NOT_READY = state;
            State state2 = new State("READY", 1);
            READY = state2;
            a = new State[]{state, state2};
        }

        public static State valueOf(String str) {
            return (State) Enum.valueOf(State.class, str);
        }

        public static State[] values() {
            return (State[]) a.clone();
        }
    }

    String getDescription();

    State getInitializationState();

    int getLatency();
}
