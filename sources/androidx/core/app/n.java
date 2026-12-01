package androidx.core.app;

import android.app.Notification;
import android.app.PendingIntent;
import android.graphics.drawable.Icon;
import android.os.Build;
import android.os.Bundle;
import android.text.SpannableStringBuilder;
import android.text.style.ForegroundColorSpan;
import android.util.Log;
import androidx.core.content.ContextCompat;
import androidx.core.graphics.drawable.IconCompat;
import defpackage.dx;
import defpackage.k71;
import defpackage.l71;
import defpackage.lh1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n extends NotificationCompat.Style {
    public static final int CALL_TYPE_INCOMING = 1;
    public static final int CALL_TYPE_ONGOING = 2;
    public static final int CALL_TYPE_SCREENING = 3;
    public static final int CALL_TYPE_UNKNOWN = 0;
    public int d;
    public Person e;
    public PendingIntent f;
    public PendingIntent g;
    public PendingIntent h;
    public boolean i;
    public Integer j;
    public Integer k;
    public IconCompat l;
    public CharSequence m;

    @Override // androidx.core.app.NotificationCompat.Style
    public final void addCompatExtras(Bundle bundle) {
        super.addCompatExtras(bundle);
        bundle.putInt(NotificationCompat.EXTRA_CALL_TYPE, this.d);
        bundle.putBoolean(NotificationCompat.EXTRA_CALL_IS_VIDEO, this.i);
        Person person = this.e;
        if (person != null) {
            if (Build.VERSION.SDK_INT >= 28) {
                bundle.putParcelable(NotificationCompat.EXTRA_CALL_PERSON, k71.b(person.toAndroidPerson()));
            } else {
                bundle.putParcelable(NotificationCompat.EXTRA_CALL_PERSON_COMPAT, person.toBundle());
            }
        }
        IconCompat iconCompat = this.l;
        if (iconCompat != null) {
            bundle.putParcelable(NotificationCompat.EXTRA_VERIFICATION_ICON, iconCompat.toIcon(this.mBuilder.mContext));
        }
        bundle.putCharSequence(NotificationCompat.EXTRA_VERIFICATION_TEXT, this.m);
        bundle.putParcelable(NotificationCompat.EXTRA_ANSWER_INTENT, this.f);
        bundle.putParcelable(NotificationCompat.EXTRA_DECLINE_INTENT, this.g);
        bundle.putParcelable(NotificationCompat.EXTRA_HANG_UP_INTENT, this.h);
        Integer num = this.j;
        if (num != null) {
            bundle.putInt(NotificationCompat.EXTRA_ANSWER_COLOR, num.intValue());
        }
        Integer num2 = this.k;
        if (num2 != null) {
            bundle.putInt(NotificationCompat.EXTRA_DECLINE_COLOR, num2.intValue());
        }
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final void apply(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
        int i = Build.VERSION.SDK_INT;
        String string = null;
        callStyleA = null;
        Notification.CallStyle callStyleA = null;
        if (i < 31) {
            Notification.Builder builder = notificationBuilderWithBuilderAccessor.getBuilder();
            Person person = this.e;
            builder.setContentTitle(person != null ? person.getName() : null);
            Bundle bundle = this.mBuilder.C;
            CharSequence charSequence = (bundle == null || !bundle.containsKey(NotificationCompat.EXTRA_TEXT)) ? null : this.mBuilder.C.getCharSequence(NotificationCompat.EXTRA_TEXT);
            if (charSequence == null) {
                int i2 = this.d;
                if (i2 == 1) {
                    string = this.mBuilder.mContext.getResources().getString(lh1.call_notification_incoming_text);
                } else if (i2 == 2) {
                    string = this.mBuilder.mContext.getResources().getString(lh1.call_notification_ongoing_text);
                } else if (i2 == 3) {
                    string = this.mBuilder.mContext.getResources().getString(lh1.call_notification_screening_text);
                }
                charSequence = string;
            }
            builder.setContentText(charSequence);
            Person person2 = this.e;
            if (person2 != null) {
                if (person2.getIcon() != null) {
                    builder.setLargeIcon(this.e.getIcon().toIcon(this.mBuilder.mContext));
                }
                Person person3 = this.e;
                if (i >= 28) {
                    k71.a(builder, person3.toAndroidPerson());
                } else {
                    builder.addPerson(person3.getUri());
                }
            }
            builder.setCategory(NotificationCompat.CATEGORY_CALL);
            return;
        }
        int i3 = this.d;
        if (i3 == 1) {
            callStyleA = l71.a(this.e.toAndroidPerson(), this.g, this.f);
        } else if (i3 == 2) {
            callStyleA = l71.b(this.e.toAndroidPerson(), this.h);
        } else if (i3 == 3) {
            callStyleA = l71.c(this.e.toAndroidPerson(), this.h, this.f);
        } else if (Log.isLoggable("NotifCompat", 3)) {
            Log.d("NotifCompat", "Unrecognized call type in CallStyle: " + String.valueOf(this.d));
        }
        if (callStyleA != null) {
            callStyleA.setBuilder(notificationBuilderWithBuilderAccessor.getBuilder());
            Integer num = this.j;
            if (num != null) {
                l71.d(callStyleA, num.intValue());
            }
            Integer num2 = this.k;
            if (num2 != null) {
                l71.e(callStyleA, num2.intValue());
            }
            l71.h(callStyleA, this.m);
            IconCompat iconCompat = this.l;
            if (iconCompat != null) {
                l71.g(callStyleA, iconCompat.toIcon(this.mBuilder.mContext));
            }
            l71.f(callStyleA, this.i);
        }
    }

    public final NotificationCompat.Action c(int i, int i2, Integer num, int i3, PendingIntent pendingIntent) {
        if (num == null) {
            num = Integer.valueOf(ContextCompat.getColor(this.mBuilder.mContext, i3));
        }
        SpannableStringBuilder spannableStringBuilder = new SpannableStringBuilder();
        spannableStringBuilder.append((CharSequence) this.mBuilder.mContext.getResources().getString(i2));
        spannableStringBuilder.setSpan(new ForegroundColorSpan(num.intValue()), 0, spannableStringBuilder.length(), 18);
        NotificationCompat.Action actionA = new g(IconCompat.createWithResource(this.mBuilder.mContext, i), spannableStringBuilder, pendingIntent).a();
        actionA.getExtras().putBoolean("key_action_priority", true);
        return actionA;
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final boolean displayCustomViewInline() {
        return true;
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final String getClassName() {
        return "androidx.core.app.NotificationCompat$CallStyle";
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final void restoreFromCompatExtras(Bundle bundle) {
        super.restoreFromCompatExtras(bundle);
        this.d = bundle.getInt(NotificationCompat.EXTRA_CALL_TYPE);
        this.i = bundle.getBoolean(NotificationCompat.EXTRA_CALL_IS_VIDEO);
        if (Build.VERSION.SDK_INT >= 28 && bundle.containsKey(NotificationCompat.EXTRA_CALL_PERSON)) {
            this.e = Person.fromAndroidPerson(dx.d(bundle.getParcelable(NotificationCompat.EXTRA_CALL_PERSON)));
        } else if (bundle.containsKey(NotificationCompat.EXTRA_CALL_PERSON_COMPAT)) {
            this.e = Person.fromBundle(bundle.getBundle(NotificationCompat.EXTRA_CALL_PERSON_COMPAT));
        }
        if (bundle.containsKey(NotificationCompat.EXTRA_VERIFICATION_ICON)) {
            this.l = IconCompat.createFromIcon((Icon) bundle.getParcelable(NotificationCompat.EXTRA_VERIFICATION_ICON));
        } else if (bundle.containsKey(NotificationCompat.EXTRA_VERIFICATION_ICON_COMPAT)) {
            this.l = IconCompat.createFromBundle(bundle.getBundle(NotificationCompat.EXTRA_VERIFICATION_ICON_COMPAT));
        }
        this.m = bundle.getCharSequence(NotificationCompat.EXTRA_VERIFICATION_TEXT);
        this.f = (PendingIntent) bundle.getParcelable(NotificationCompat.EXTRA_ANSWER_INTENT);
        this.g = (PendingIntent) bundle.getParcelable(NotificationCompat.EXTRA_DECLINE_INTENT);
        this.h = (PendingIntent) bundle.getParcelable(NotificationCompat.EXTRA_HANG_UP_INTENT);
        this.j = bundle.containsKey(NotificationCompat.EXTRA_ANSWER_COLOR) ? Integer.valueOf(bundle.getInt(NotificationCompat.EXTRA_ANSWER_COLOR)) : null;
        this.k = bundle.containsKey(NotificationCompat.EXTRA_DECLINE_COLOR) ? Integer.valueOf(bundle.getInt(NotificationCompat.EXTRA_DECLINE_COLOR)) : null;
    }
}
