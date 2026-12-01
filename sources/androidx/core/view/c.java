package androidx.core.view;

import android.view.KeyEvent;
import android.view.View;
import android.view.View$OnUnhandledKeyEventListener;
import androidx.core.view.autofill.AutofillIdCompat;
import defpackage.qv1;
import defpackage.tg1;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class c {
    public static void a(View view, final ViewCompat.OnUnhandledKeyEventListenerCompat onUnhandledKeyEventListenerCompat) {
        int i = tg1.tag_unhandled_key_listeners;
        qv1 qv1Var = (qv1) view.getTag(i);
        if (qv1Var == null) {
            qv1Var = new qv1(0);
            view.setTag(i, qv1Var);
        }
        Objects.requireNonNull(onUnhandledKeyEventListenerCompat);
        View$OnUnhandledKeyEventListener view$OnUnhandledKeyEventListener = new View$OnUnhandledKeyEventListener() { // from class: ob2
            public final boolean onUnhandledKeyEvent(View view2, KeyEvent keyEvent) {
                return onUnhandledKeyEventListenerCompat.onUnhandledKeyEvent(view2, keyEvent);
            }
        };
        qv1Var.put(onUnhandledKeyEventListenerCompat, view$OnUnhandledKeyEventListener);
        view.addOnUnhandledKeyEventListener(view$OnUnhandledKeyEventListener);
    }

    public static CharSequence b(View view) {
        return view.getAccessibilityPaneTitle();
    }

    public static boolean c(View view) {
        return view.isAccessibilityHeading();
    }

    public static boolean d(View view) {
        return view.isScreenReaderFocusable();
    }

    public static void e(View view, ViewCompat.OnUnhandledKeyEventListenerCompat onUnhandledKeyEventListenerCompat) {
        View$OnUnhandledKeyEventListener view$OnUnhandledKeyEventListener;
        qv1 qv1Var = (qv1) view.getTag(tg1.tag_unhandled_key_listeners);
        if (qv1Var == null || (view$OnUnhandledKeyEventListener = (View$OnUnhandledKeyEventListener) qv1Var.get(onUnhandledKeyEventListenerCompat)) == null) {
            return;
        }
        view.removeOnUnhandledKeyEventListener(view$OnUnhandledKeyEventListener);
    }

    public static <T> T f(View view, int i) {
        return (T) view.requireViewById(i);
    }

    public static void g(View view, boolean z) {
        view.setAccessibilityHeading(z);
    }

    public static void h(View view, CharSequence charSequence) {
        view.setAccessibilityPaneTitle(charSequence);
    }

    public static void i(View view, AutofillIdCompat autofillIdCompat) {
        view.setAutofillId(autofillIdCompat == null ? null : autofillIdCompat.toAutofillId());
    }

    public static void j(View view, boolean z) {
        view.setScreenReaderFocusable(z);
    }
}
