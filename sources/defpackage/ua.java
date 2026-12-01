package defpackage;

import android.app.ForegroundServiceStartNotAllowedException;
import android.app.Notification;
import android.app.RemoteInput;
import android.content.Context;
import android.content.LocusId;
import android.content.res.Resources;
import android.graphics.Canvas;
import android.graphics.Insets;
import android.graphics.Matrix;
import android.graphics.Rect;
import android.os.Trace;
import android.view.DisplayCutout;
import android.view.View;
import android.view.ViewGroup;
import android.view.ViewStructure;
import android.view.autofill.AutofillId;
import android.view.contentcapture.ContentCaptureSession;
import android.widget.ImageView;
import androidx.work.Logger;
import androidx.work.impl.foreground.SystemForegroundService;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ua {
    public static void A(RemoteInput.Builder builder, int i) {
        builder.setEditChoicesBeforeSending(i);
    }

    public static void B(Notification.Builder builder, Object obj) {
        builder.setLocusId((LocusId) obj);
    }

    public static void C(SystemForegroundService systemForegroundService, int i, Notification notification, int i2) {
        systemForegroundService.startForeground(i, notification, i2);
    }

    public static void D(SystemForegroundService systemForegroundService, int i, Notification notification, int i2) {
        try {
            systemForegroundService.startForeground(i, notification, i2);
        } catch (ForegroundServiceStartNotAllowedException e) {
            Logger.get().warning(SystemForegroundService.e, "Unable to start foreground service", e);
        } catch (SecurityException e2) {
            Logger.get().warning(SystemForegroundService.e, "Unable to start foreground service", e2);
        }
    }

    public static void E(ViewGroup viewGroup, boolean z) {
        viewGroup.suppressLayout(z);
    }

    public static void a(ImageView imageView, Matrix matrix) {
        imageView.animateTransform(matrix);
    }

    public static LocusId b(String str) {
        return new LocusId(str);
    }

    public static DisplayCutout c(Insets insets, Rect rect, Rect rect2, Rect rect3, Rect rect4) {
        return new DisplayCutout(insets, rect, rect2, rect3, rect4);
    }

    public static void d(Canvas canvas) {
        canvas.disableZ();
    }

    public static void e(Canvas canvas) {
        canvas.enableZ();
    }

    public static boolean f(Notification notification) {
        return notification.getAllowSystemGeneratedContextualActions();
    }

    public static Notification.BubbleMetadata g(Notification notification) {
        return notification.getBubbleMetadata();
    }

    public static int h(ViewGroup viewGroup, int i) {
        return viewGroup.getChildDrawingOrder(i);
    }

    public static int i(RemoteInput remoteInput) {
        return remoteInput.getEditChoicesBeforeSending();
    }

    public static int j(RemoteInput remoteInput) {
        return remoteInput.getEditChoicesBeforeSending();
    }

    public static String k(LocusId locusId) {
        return locusId.getId();
    }

    public static LocusId l(Notification notification) {
        return notification.getLocusId();
    }

    public static String m(Context context) {
        return context.getOpPackageName();
    }

    public static boolean n(Notification.Action action) {
        return action.isContextual();
    }

    public static boolean o() {
        return Trace.isEnabled();
    }

    public static AutofillId p(ContentCaptureSession contentCaptureSession, AutofillId autofillId, long j) {
        return contentCaptureSession.newAutofillId(autofillId, j);
    }

    public static ViewStructure q(ContentCaptureSession contentCaptureSession, View view) {
        return contentCaptureSession.newViewStructure(view);
    }

    public static ViewStructure r(ContentCaptureSession contentCaptureSession, AutofillId autofillId, long j) {
        return contentCaptureSession.newVirtualViewStructure(autofillId, j);
    }

    public static void s(ContentCaptureSession contentCaptureSession, ViewStructure viewStructure) {
        contentCaptureSession.notifyViewAppeared(viewStructure);
    }

    public static void t(ContentCaptureSession contentCaptureSession, AutofillId autofillId, CharSequence charSequence) {
        contentCaptureSession.notifyViewTextChanged(autofillId, charSequence);
    }

    public static void u(ContentCaptureSession contentCaptureSession, AutofillId autofillId, long[] jArr) {
        contentCaptureSession.notifyViewsDisappeared(autofillId, jArr);
    }

    public static Insets v(int i, int i2, int i3, int i4) {
        return Insets.of(i, i2, i3, i4);
    }

    public static void w(Resources.Theme theme) {
        theme.rebase();
    }

    public static void x(Notification.Builder builder, boolean z) {
        builder.setAllowSystemGeneratedContextualActions(z);
    }

    public static void y(Notification.Builder builder, Notification.BubbleMetadata bubbleMetadata) {
        builder.setBubbleMetadata(bubbleMetadata);
    }

    public static void z(Notification.Action.Builder builder, boolean z) {
        builder.setContextual(z);
    }
}
