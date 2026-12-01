package defpackage;

import android.app.Activity;
import android.app.Notification;
import android.app.NotificationManager;
import android.app.job.JobParameters;
import android.content.Context;
import android.content.res.Configuration;
import android.content.res.Resources;
import android.graphics.Bitmap;
import android.icu.text.DecimalFormatSymbols;
import android.icu.util.ULocale;
import android.net.Uri;
import android.os.LocaleList;
import android.os.UserManager;
import android.view.DragAndDropPermissions;
import android.view.DragEvent;
import android.view.PointerIcon;
import android.view.accessibility.AccessibilityNodeInfo;
import android.view.accessibility.AccessibilityWindowInfo;
import android.widget.RemoteViews;
import androidx.core.os.LocaleListCompat;
import java.io.File;
import java.util.Locale;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class d1 {
    public static void A(Notification.Builder builder, RemoteViews remoteViews) {
        builder.setCustomContentView(remoteViews);
    }

    public static void B(Notification.Builder builder, RemoteViews remoteViews) {
        builder.setCustomHeadsUpContentView(remoteViews);
    }

    public static void C(Configuration configuration, LocaleListCompat localeListCompat) {
        configuration.setLocales((LocaleList) localeListCompat.unwrap());
    }

    public static void D(Notification.Builder builder, CharSequence[] charSequenceArr) {
        builder.setRemoteInputHistory(charSequenceArr);
    }

    public static ULocale a(Object obj) {
        return ULocale.addLikelySubtags((ULocale) obj);
    }

    public static boolean b(NotificationManager notificationManager) {
        return notificationManager.areNotificationsEnabled();
    }

    public static PointerIcon c(Bitmap bitmap, float f, float f2) {
        return PointerIcon.create(bitmap, f, f2);
    }

    public static Notification.MediaStyle d() {
        return new Notification.DecoratedMediaCustomViewStyle();
    }

    public static Context e(Context context) {
        return context.createDeviceProtectedStorageContext();
    }

    public static LocaleList f(Locale... localeArr) {
        return new LocaleList(localeArr);
    }

    public static ULocale g(Locale locale) {
        return ULocale.forLocale(locale);
    }

    public static LocaleList h() {
        return LocaleList.getAdjustedDefault();
    }

    public static boolean i(Notification.Action action) {
        return action.getAllowGeneratedReplies();
    }

    public static AccessibilityNodeInfo j(AccessibilityWindowInfo accessibilityWindowInfo) {
        return accessibilityWindowInfo.getAnchor();
    }

    public static File k(Context context) {
        return context.getDataDir();
    }

    public static LocaleList l() {
        return LocaleList.getDefault();
    }

    public static DecimalFormatSymbols m(Locale locale) {
        return DecimalFormatSymbols.getInstance(locale);
    }

    public static LocaleList n(Configuration configuration) {
        return configuration.getLocales();
    }

    public static String o(Object obj) {
        return ((ULocale) obj).getScript();
    }

    public static PointerIcon p(Context context, int i) {
        return PointerIcon.getSystemIcon(context, i);
    }

    public static CharSequence q(AccessibilityWindowInfo accessibilityWindowInfo) {
        return accessibilityWindowInfo.getTitle();
    }

    public static String[] r(JobParameters jobParameters) {
        return jobParameters.getTriggeredContentAuthorities();
    }

    public static Uri[] s(JobParameters jobParameters) {
        return jobParameters.getTriggeredContentUris();
    }

    public static boolean t(Context context) {
        return context.isDeviceProtectedStorage();
    }

    public static boolean u(Context context) {
        return ((UserManager) context.getSystemService(UserManager.class)).isUserUnlocked();
    }

    public static PointerIcon v(Resources resources, int i) {
        return PointerIcon.load(resources, i);
    }

    public static void w(DragAndDropPermissions dragAndDropPermissions) {
        dragAndDropPermissions.release();
    }

    public static DragAndDropPermissions x(Activity activity, DragEvent dragEvent) {
        return activity.requestDragAndDropPermissions(dragEvent);
    }

    public static void y(Notification.Action.Builder builder, boolean z) {
        builder.setAllowGeneratedReplies(z);
    }

    public static void z(Notification.Builder builder, RemoteViews remoteViews) {
        builder.setCustomBigContentView(remoteViews);
    }
}
