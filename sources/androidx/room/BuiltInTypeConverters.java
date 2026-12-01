package androidx.room;

import defpackage.g60;
import java.lang.annotation.Retention;
import java.lang.annotation.RetentionPolicy;
import java.lang.annotation.Target;
import kotlin.enums.EnumEntries;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@Target({})
@Retention(RetentionPolicy.CLASS)
public @interface BuiltInTypeConverters {

    /* JADX WARN: Failed to restore enum class, 'enum' modifier and super class removed */
    /* JADX WARN: Unknown enum class pattern. Please report as an issue! */
    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class State {
        public static final State DISABLED;
        public static final State ENABLED;
        public static final State INHERITED;
        public static final /* synthetic */ State[] a;
        public static final /* synthetic */ g60 b;

        static {
            State state = new State("ENABLED", 0);
            ENABLED = state;
            State state2 = new State("DISABLED", 1);
            DISABLED = state2;
            State state3 = new State("INHERITED", 2);
            INHERITED = state3;
            State[] stateArr = {state, state2, state3};
            a = stateArr;
            b = new g60(stateArr);
        }

        public static EnumEntries<State> getEntries() {
            return b;
        }

        public static State valueOf(String str) {
            return (State) Enum.valueOf(State.class, str);
        }

        public static State[] values() {
            return (State[]) a.clone();
        }
    }
}
