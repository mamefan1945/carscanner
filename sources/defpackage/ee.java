package defpackage;

import androidx.constraintlayout.core.state.State;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class ee {
    public static final /* synthetic */ int[] a;

    static {
        int[] iArr = new int[State.Direction.values().length];
        a = iArr;
        try {
            iArr[State.Direction.LEFT.ordinal()] = 1;
        } catch (NoSuchFieldError unused) {
        }
        try {
            a[State.Direction.START.ordinal()] = 2;
        } catch (NoSuchFieldError unused2) {
        }
        try {
            a[State.Direction.RIGHT.ordinal()] = 3;
        } catch (NoSuchFieldError unused3) {
        }
        try {
            a[State.Direction.END.ordinal()] = 4;
        } catch (NoSuchFieldError unused4) {
        }
        try {
            a[State.Direction.TOP.ordinal()] = 5;
        } catch (NoSuchFieldError unused5) {
        }
        try {
            a[State.Direction.BOTTOM.ordinal()] = 6;
        } catch (NoSuchFieldError unused6) {
        }
    }
}
