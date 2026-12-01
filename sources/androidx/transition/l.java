package androidx.transition;

import defpackage.my1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public interface l {
    public static final l ON_START = new my1(7);
    public static final l ON_END = new my1(8);
    public static final l ON_CANCEL = new my1(9);
    public static final l ON_PAUSE = new my1(10);
    public static final l ON_RESUME = new my1(11);

    void a(Transition.TransitionListener transitionListener, Transition transition, boolean z);
}
