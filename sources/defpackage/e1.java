package defpackage;

import android.app.ActivityOptions;
import android.app.Notification;
import android.app.RemoteInput;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.content.Intent;
import android.content.IntentFilter;
import android.content.res.ColorStateList;
import android.graphics.Bitmap;
import android.graphics.Color;
import android.graphics.ColorSpace;
import android.graphics.PorterDuff;
import android.graphics.drawable.Icon;
import android.location.Location;
import android.media.AudioAttributes;
import android.media.AudioFocusRequest;
import android.media.AudioManager;
import android.os.Bundle;
import android.os.Handler;
import android.view.MenuItem;
import android.view.ViewConfiguration;
import android.view.accessibility.AccessibilityWindowInfo;
import android.widget.TextView;
import androidx.car.app.model.DateTimeWithZone;
import androidx.car.app.model.DurationSpan;
import androidx.core.content.ContextCompat;
import java.time.Duration;
import java.time.LocalDateTime;
import java.time.ZoneId;
import java.time.ZoneOffset;
import java.time.ZonedDateTime;
import java.time.format.TextStyle;
import java.util.Locale;
import java.util.Map;
import java.util.Objects;
import java.util.Set;
import java.util.concurrent.TimeUnit;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class e1 {
    public static CharSequence A(Notification notification) {
        return notification.getSettingsText();
    }

    public static String B(Notification notification) {
        return notification.getShortcutId();
    }

    public static float C(Location location) {
        return location.getSpeedAccuracyMetersPerSecond();
    }

    public static long D(Notification notification) {
        return notification.getTimeoutAfter();
    }

    public static CharSequence E(MenuItem menuItem) {
        return menuItem.getTooltipText();
    }

    public static float F(Location location) {
        return location.getVerticalAccuracyMeters();
    }

    public static boolean G(Location location) {
        return location.hasBearingAccuracy();
    }

    public static boolean H(Location location) {
        return location.hasSpeedAccuracy();
    }

    public static boolean I(Location location) {
        return location.hasVerticalAccuracy();
    }

    public static boolean J(AccessibilityWindowInfo accessibilityWindowInfo) {
        return accessibilityWindowInfo.isInPictureInPictureMode();
    }

    public static Bundle K() {
        return ActivityOptions.makeBasic().setLaunchDisplayId(0).toBundle();
    }

    public static Intent L(Context context, BroadcastReceiver broadcastReceiver, IntentFilter intentFilter, String str, Handler handler, int i) {
        return ((i & 4) == 0 || str != null) ? context.registerReceiver(broadcastReceiver, intentFilter, str, handler, i & 1) : context.registerReceiver(broadcastReceiver, intentFilter, ContextCompat.a(context), handler);
    }

    public static Intent M(Context context, BroadcastReceiver broadcastReceiver, IntentFilter intentFilter, String str, Handler handler, int i) {
        return context.registerReceiver(broadcastReceiver, intentFilter, str, handler, i);
    }

    public static int N(AudioManager audioManager, AudioFocusRequest audioFocusRequest) {
        return audioManager.requestAudioFocus(audioFocusRequest);
    }

    public static void O(RemoteInput.Builder builder, String str) {
        builder.setAllowDataType(str, true);
    }

    public static void P(MenuItem menuItem, char c, int i) {
        menuItem.setAlphabeticShortcut(c, i);
    }

    public static void Q(TextView textView, int i, int i2, int i3, int i4) {
        textView.setAutoSizeTextTypeUniformWithConfiguration(i, i2, i3, i4);
    }

    public static void R(TextView textView, int[] iArr, int i) {
        textView.setAutoSizeTextTypeUniformWithPresetSizes(iArr, i);
    }

    public static void S(TextView textView, int i) {
        textView.setAutoSizeTextTypeWithDefaults(i);
    }

    public static void T(Notification.Builder builder, int i) {
        builder.setBadgeIconType(i);
    }

    public static void U(Notification.Builder builder, boolean z) {
        builder.setColorized(z);
    }

    public static void V(MenuItem menuItem, CharSequence charSequence) {
        menuItem.setContentDescription(charSequence);
    }

    public static void W(Notification.Builder builder, int i) {
        builder.setGroupAlertBehavior(i);
    }

    public static void X(MenuItem menuItem, ColorStateList colorStateList) {
        menuItem.setIconTintList(colorStateList);
    }

    public static void Y(MenuItem menuItem, PorterDuff.Mode mode) {
        menuItem.setIconTintMode(mode);
    }

    public static void Z(MenuItem menuItem, char c, int i) {
        menuItem.setNumericShortcut(c, i);
    }

    public static int a(AudioManager audioManager, AudioFocusRequest audioFocusRequest) {
        return audioManager.abandonAudioFocusRequest(audioFocusRequest);
    }

    public static void a0(Notification.Builder builder, CharSequence charSequence) {
        builder.setSettingsText(charSequence);
    }

    public static void b(androidx.core.app.RemoteInput remoteInput, Intent intent, Map map) {
        RemoteInput.addDataResultToIntent(pl0.l(remoteInput), intent, map);
    }

    public static void b0(MenuItem menuItem, char c, char c2, int i, int i2) {
        menuItem.setShortcut(c, c2, i, i2);
    }

    public static Color c(Color color, Color color2) {
        if (!Objects.equals(color.getModel(), color2.getModel())) {
            StringBuilder sb = new StringBuilder("Color models must match (");
            sb.append(color.getModel());
            ColorSpace.Model model = color2.getModel();
            sb.append(" vs. ");
            sb.append(model);
            sb.append(")");
            throw new IllegalArgumentException(sb.toString());
        }
        if (!Objects.equals(color2.getColorSpace(), color.getColorSpace())) {
            color = color.convert(color2.getColorSpace());
        }
        float[] components = color.getComponents();
        float[] components2 = color2.getComponents();
        float fAlpha = color.alpha();
        float fAlpha2 = (1.0f - fAlpha) * color2.alpha();
        int componentCount = color2.getComponentCount() - 1;
        float f = fAlpha + fAlpha2;
        components2[componentCount] = f;
        if (f > qf.HUE_RED) {
            fAlpha /= f;
            fAlpha2 /= f;
        }
        for (int i = 0; i < componentCount; i++) {
            components2[i] = (components2[i] * fAlpha2) + (components[i] * fAlpha);
        }
        return Color.valueOf(components2, color2.getColorSpace());
    }

    public static void c0(Notification.Builder builder, String str) {
        builder.setShortcutId(str);
    }

    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r0v2, types: [java.time.LocalDateTime] */
    public static DateTimeWithZone d(ZonedDateTime zonedDateTime) {
        Objects.requireNonNull(zonedDateTime);
        ?? localDateTime = zonedDateTime.toLocalDateTime();
        ZoneId zone = zonedDateTime.getZone();
        ZoneOffset offset = zone.getRules().getOffset((LocalDateTime) localDateTime);
        return DateTimeWithZone.create(TimeUnit.SECONDS.toMillis(localDateTime.toEpochSecond(offset)), offset.getTotalSeconds(), zone.getDisplayName(TextStyle.SHORT, Locale.getDefault()));
    }

    public static void d0(Notification.Builder builder, long j) {
        builder.setTimeoutAfter(j);
    }

    public static DurationSpan e(Duration duration) {
        Objects.requireNonNull(duration);
        return new DurationSpan(duration.getSeconds());
    }

    public static void e0(MenuItem menuItem, CharSequence charSequence) {
        menuItem.setTooltipText(charSequence);
    }

    public static Notification.Builder f(Context context, String str) {
        return new Notification.Builder(context, str);
    }

    public static void f0(Context context, Intent intent) {
        context.startForegroundService(intent);
    }

    public static AudioFocusRequest g(int i, AudioAttributes audioAttributes, boolean z, AudioManager.OnAudioFocusChangeListener onAudioFocusChangeListener, Handler handler) {
        return new AudioFocusRequest.Builder(i).setAudioAttributes(audioAttributes).setWillPauseWhenDucked(z).setOnAudioFocusChangeListener(onAudioFocusChangeListener, handler).build();
    }

    public static final long g0(Duration duration) {
        return duration.toMillis();
    }

    public static Icon h(Bitmap bitmap) {
        return Icon.createWithAdaptiveBitmap(bitmap);
    }

    public static Set i(RemoteInput remoteInput) {
        return remoteInput.getAllowedDataTypes();
    }

    public static int j(MenuItem menuItem) {
        return menuItem.getAlphabeticModifiers();
    }

    public static int k(TextView textView) {
        return textView.getAutoSizeMaxTextSize();
    }

    public static int l(TextView textView) {
        return textView.getAutoSizeMinTextSize();
    }

    public static int m(TextView textView) {
        return textView.getAutoSizeStepGranularity();
    }

    public static int[] n(TextView textView) {
        return textView.getAutoSizeTextAvailableSizes();
    }

    public static int o(TextView textView) {
        return textView.getAutoSizeTextType();
    }

    public static int p(Notification notification) {
        return notification.getBadgeIconType();
    }

    public static float q(Location location) {
        return location.getBearingAccuracyDegrees();
    }

    public static String r(Notification notification) {
        return notification.getChannelId();
    }

    public static CharSequence s(MenuItem menuItem) {
        return menuItem.getContentDescription();
    }

    public static Map t(Intent intent, String str) {
        return RemoteInput.getDataResultsFromIntent(intent, str);
    }

    public static int u(Notification notification) {
        return notification.getGroupAlertBehavior();
    }

    public static ColorStateList v(MenuItem menuItem) {
        return menuItem.getIconTintList();
    }

    public static PorterDuff.Mode w(MenuItem menuItem) {
        return menuItem.getIconTintMode();
    }

    public static int x(MenuItem menuItem) {
        return menuItem.getNumericModifiers();
    }

    public static float y(ViewConfiguration viewConfiguration) {
        return viewConfiguration.getScaledHorizontalScrollFactor();
    }

    public static float z(ViewConfiguration viewConfiguration) {
        return viewConfiguration.getScaledVerticalScrollFactor();
    }
}
