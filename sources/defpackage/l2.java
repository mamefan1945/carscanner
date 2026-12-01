package defpackage;

import android.app.Activity;
import android.app.Notification;
import android.app.Person;
import android.app.RemoteInput;
import android.app.job.JobParameters;
import android.content.Context;
import android.content.Intent;
import android.content.pm.PackageInfo;
import android.content.pm.PackageManager;
import android.content.pm.Signature;
import android.content.pm.SigningInfo;
import android.graphics.Bitmap;
import android.graphics.Picture;
import android.graphics.Rect;
import android.graphics.drawable.Icon;
import android.icu.text.DecimalFormatSymbols;
import android.media.AudioManager;
import android.net.Network;
import android.net.Uri;
import android.os.Handler;
import android.os.Looper;
import android.security.keystore.KeyGenParameterSpec;
import android.text.PrecomputedText;
import android.view.DisplayCutout;
import android.view.View;
import android.view.ViewConfiguration;
import android.view.Window;
import android.widget.TextView;
import java.util.List;
import java.util.concurrent.Executor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class l2 {
    public static boolean A(PackageManager packageManager, String str, byte[] bArr, int i) {
        return packageManager.hasSigningCertificate(str, bArr, i);
    }

    public static boolean B(KeyGenParameterSpec keyGenParameterSpec) {
        return keyGenParameterSpec.isStrongBoxBacked();
    }

    public static View C(Activity activity, int i) {
        return activity.requireViewById(i);
    }

    public static View D(Window window, int i) {
        return window.requireViewById(i);
    }

    public static void E(TextView textView, int i) {
        textView.setFirstBaselineToTopHeight(i);
    }

    public static void F(Intent intent, int i) {
        RemoteInput.setResultsSource(intent, i);
    }

    public static void G(Notification.Action.Builder builder, int i) {
        builder.setSemanticAction(i);
    }

    public static boolean H(ViewConfiguration viewConfiguration) {
        return viewConfiguration.shouldShowMenuShortcutsWhenKeyboardPresent();
    }

    public static void a(Notification.Builder builder, Person person) {
        builder.addPerson(person);
    }

    public static Handler b(Looper looper) {
        return Handler.createAsync(looper);
    }

    public static Handler c(Looper looper) {
        return Handler.createAsync(looper);
    }

    public static Bitmap d(Picture picture) {
        return Bitmap.createBitmap(picture);
    }

    public static DisplayCutout e(Rect rect, List list) {
        return new DisplayCutout(rect, list);
    }

    public static Signature[] f(SigningInfo signingInfo) {
        return signingInfo.getApkContentsSigners();
    }

    public static List g(DisplayCutout displayCutout) {
        return displayCutout.getBoundingRects();
    }

    public static String[] h(DecimalFormatSymbols decimalFormatSymbols) {
        return decimalFormatSymbols.getDigitStrings();
    }

    public static long i(PackageInfo packageInfo) {
        return packageInfo.getLongVersionCode();
    }

    public static Executor j(Context context) {
        return context.getMainExecutor();
    }

    public static Network k(JobParameters jobParameters) {
        return jobParameters.getNetwork();
    }

    public static int l(Object obj) {
        return ((Icon) obj).getResId();
    }

    public static String m(Object obj) {
        return ((Icon) obj).getResPackage();
    }

    public static int n(Intent intent) {
        return RemoteInput.getResultsSource(intent);
    }

    public static int o(DisplayCutout displayCutout) {
        return displayCutout.getSafeInsetBottom();
    }

    public static int p(DisplayCutout displayCutout) {
        return displayCutout.getSafeInsetLeft();
    }

    public static int q(DisplayCutout displayCutout) {
        return displayCutout.getSafeInsetRight();
    }

    public static int r(DisplayCutout displayCutout) {
        return displayCutout.getSafeInsetTop();
    }

    public static int s(ViewConfiguration viewConfiguration) {
        return viewConfiguration.getScaledHoverSlop();
    }

    public static int t(Notification.Action action) {
        return action.getSemanticAction();
    }

    public static Signature[] u(SigningInfo signingInfo) {
        return signingInfo.getSigningCertificateHistory();
    }

    public static int v(AudioManager audioManager, int i) {
        return audioManager.getStreamMinVolume(i);
    }

    public static PrecomputedText.Params w(TextView textView) {
        return textView.getTextMetricsParams();
    }

    public static int x(Object obj) {
        return ((Icon) obj).getType();
    }

    public static Uri y(Object obj) {
        return ((Icon) obj).getUri();
    }

    public static boolean z(SigningInfo signingInfo) {
        return signingInfo.hasMultipleSigners();
    }
}
