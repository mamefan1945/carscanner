package androidx.core.app;

import android.app.Notification;
import android.content.res.ColorStateList;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcelable;
import android.text.SpannableStringBuilder;
import android.text.TextUtils;
import android.text.style.TextAppearanceSpan;
import defpackage.mp0;
import defpackage.n71;
import defpackage.nf;
import defpackage.o71;
import defpackage.p71;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r extends NotificationCompat.Style {
    public static final int MAXIMUM_RETAINED_MESSAGES = 25;
    public final ArrayList d = new ArrayList();
    public final ArrayList e = new ArrayList();
    public Person f;
    public CharSequence g;
    public Boolean h;

    @Override // androidx.core.app.NotificationCompat.Style
    public final void addCompatExtras(Bundle bundle) {
        super.addCompatExtras(bundle);
        if (Build.VERSION.SDK_INT < 28) {
            bundle.putCharSequence(NotificationCompat.EXTRA_SELF_DISPLAY_NAME, this.f.getName());
            bundle.putBundle(NotificationCompat.EXTRA_MESSAGING_STYLE_USER, this.f.toBundle());
            bundle.putCharSequence(NotificationCompat.EXTRA_HIDDEN_CONVERSATION_TITLE, this.g);
            if (this.g != null && this.h.booleanValue()) {
                bundle.putCharSequence(NotificationCompat.EXTRA_CONVERSATION_TITLE, this.g);
            }
            ArrayList arrayList = this.d;
            if (!arrayList.isEmpty()) {
                bundle.putParcelableArray(NotificationCompat.EXTRA_MESSAGES, q.a(arrayList));
            }
            ArrayList arrayList2 = this.e;
            if (!arrayList2.isEmpty()) {
                bundle.putParcelableArray(NotificationCompat.EXTRA_HISTORIC_MESSAGES, q.a(arrayList2));
            }
            Boolean bool = this.h;
            if (bool != null) {
                bundle.putBoolean(NotificationCompat.EXTRA_IS_GROUP_CONVERSATION, bool.booleanValue());
            }
        }
    }

    /* JADX WARN: Code duplicated, block: B:11:0x001c  */
    @Override // androidx.core.app.NotificationCompat.Style
    public final void apply(NotificationBuilderWithBuilderAccessor notificationBuilderWithBuilderAccessor) {
        boolean zBooleanValue;
        q qVar;
        boolean z;
        NotificationCompat.Builder builder = this.mBuilder;
        int i = 0;
        if (builder == null || builder.mContext.getApplicationInfo().targetSdkVersion >= 28 || this.h != null) {
            Boolean bool = this.h;
            if (bool != null) {
                zBooleanValue = bool.booleanValue();
            } else {
                zBooleanValue = false;
            }
        } else if (this.g != null) {
            zBooleanValue = true;
        } else {
            zBooleanValue = false;
        }
        this.h = Boolean.valueOf(zBooleanValue);
        int i2 = Build.VERSION.SDK_INT;
        ArrayList arrayList = this.d;
        if (i2 >= 24) {
            Person person = this.f;
            Notification.MessagingStyle messagingStyleA = i2 >= 28 ? p71.a(person.toAndroidPerson()) : n71.b(person.getName());
            int size = arrayList.size();
            int i3 = 0;
            while (i3 < size) {
                Object obj = arrayList.get(i3);
                i3++;
                n71.a(mp0.d(messagingStyleA), ((q) obj).c());
            }
            if (Build.VERSION.SDK_INT >= 26) {
                ArrayList arrayList2 = this.e;
                int size2 = arrayList2.size();
                while (i < size2) {
                    Object obj2 = arrayList2.get(i);
                    i++;
                    o71.a(mp0.d(messagingStyleA), ((q) obj2).c());
                }
            }
            if (this.h.booleanValue() || Build.VERSION.SDK_INT >= 28) {
                n71.c(mp0.d(messagingStyleA), this.g);
            }
            if (Build.VERSION.SDK_INT >= 28) {
                p71.c(mp0.d(messagingStyleA), this.h.booleanValue());
            }
            messagingStyleA.setBuilder(notificationBuilderWithBuilderAccessor.getBuilder());
            return;
        }
        int size3 = arrayList.size() - 1;
        while (true) {
            if (size3 < 0) {
                if (arrayList.isEmpty()) {
                    qVar = null;
                    break;
                } else {
                    qVar = (q) arrayList.get(arrayList.size() - 1);
                    break;
                }
            }
            qVar = (q) arrayList.get(size3);
            Person person2 = qVar.c;
            if (person2 != null && !TextUtils.isEmpty(person2.getName())) {
                break;
            } else {
                size3--;
            }
        }
        if (this.g != null && this.h.booleanValue()) {
            notificationBuilderWithBuilderAccessor.getBuilder().setContentTitle(this.g);
        } else if (qVar != null) {
            Person person3 = qVar.c;
            notificationBuilderWithBuilderAccessor.getBuilder().setContentTitle("");
            if (person3 != null) {
                notificationBuilderWithBuilderAccessor.getBuilder().setContentTitle(person3.getName());
            }
        }
        if (qVar != null) {
            notificationBuilderWithBuilderAccessor.getBuilder().setContentText(this.g != null ? c(qVar) : qVar.a);
        }
        SpannableStringBuilder spannableStringBuilder = new SpannableStringBuilder();
        if (this.g != null) {
            z = true;
            break;
        }
        int size4 = arrayList.size() - 1;
        while (true) {
            if (size4 < 0) {
                z = false;
                break;
            }
            Person person4 = ((q) arrayList.get(size4)).c;
            if (person4 != null && person4.getName() == null) {
                z = true;
                break;
            }
            size4--;
        }
        for (int size5 = arrayList.size() - 1; size5 >= 0; size5--) {
            q qVar2 = (q) arrayList.get(size5);
            CharSequence charSequenceC = z ? c(qVar2) : qVar2.a;
            if (size5 != arrayList.size() - 1) {
                spannableStringBuilder.insert(0, (CharSequence) "\n");
            }
            spannableStringBuilder.insert(0, charSequenceC);
        }
        new Notification.BigTextStyle(notificationBuilderWithBuilderAccessor.getBuilder()).setBigContentTitle(null).bigText(spannableStringBuilder);
    }

    public final SpannableStringBuilder c(q qVar) {
        nf nfVarC = nf.c();
        SpannableStringBuilder spannableStringBuilder = new SpannableStringBuilder();
        Person person = qVar.c;
        CharSequence name = person == null ? "" : person.getName();
        int color = -16777216;
        if (TextUtils.isEmpty(name)) {
            name = this.f.getName();
            if (this.mBuilder.getColor() != 0) {
                color = this.mBuilder.getColor();
            }
        }
        SpannableStringBuilder spannableStringBuilderD = nfVarC.d(name, nfVarC.b);
        spannableStringBuilder.append((CharSequence) spannableStringBuilderD);
        spannableStringBuilder.setSpan(new TextAppearanceSpan(null, 0, 0, ColorStateList.valueOf(color), null), spannableStringBuilder.length() - spannableStringBuilderD.length(), spannableStringBuilder.length(), 33);
        CharSequence charSequence = qVar.a;
        spannableStringBuilder.append((CharSequence) "  ").append((CharSequence) nfVarC.d(charSequence != null ? charSequence : "", nfVarC.b));
        return spannableStringBuilder;
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final void clearCompatExtraKeys(Bundle bundle) {
        super.clearCompatExtraKeys(bundle);
        bundle.remove(NotificationCompat.EXTRA_MESSAGING_STYLE_USER);
        bundle.remove(NotificationCompat.EXTRA_SELF_DISPLAY_NAME);
        bundle.remove(NotificationCompat.EXTRA_CONVERSATION_TITLE);
        bundle.remove(NotificationCompat.EXTRA_HIDDEN_CONVERSATION_TITLE);
        bundle.remove(NotificationCompat.EXTRA_MESSAGES);
        bundle.remove(NotificationCompat.EXTRA_HISTORIC_MESSAGES);
        bundle.remove(NotificationCompat.EXTRA_IS_GROUP_CONVERSATION);
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final String getClassName() {
        return "androidx.core.app.NotificationCompat$MessagingStyle";
    }

    @Override // androidx.core.app.NotificationCompat.Style
    public final void restoreFromCompatExtras(Bundle bundle) {
        super.restoreFromCompatExtras(bundle);
        ArrayList arrayList = this.d;
        arrayList.clear();
        Person personB = (Build.VERSION.SDK_INT < 28 || !bundle.containsKey("android.messagingUser")) ? null : p71.b(bundle, "android.messagingUser");
        if (personB != null) {
            this.f = personB;
        } else if (bundle.containsKey(NotificationCompat.EXTRA_MESSAGING_STYLE_USER)) {
            this.f = Person.fromBundle(bundle.getBundle(NotificationCompat.EXTRA_MESSAGING_STYLE_USER));
        } else {
            this.f = new Person.Builder().setName(bundle.getString(NotificationCompat.EXTRA_SELF_DISPLAY_NAME)).build();
        }
        CharSequence charSequence = bundle.getCharSequence(NotificationCompat.EXTRA_CONVERSATION_TITLE);
        this.g = charSequence;
        if (charSequence == null) {
            this.g = bundle.getCharSequence(NotificationCompat.EXTRA_HIDDEN_CONVERSATION_TITLE);
        }
        Parcelable[] parcelableArray = bundle.getParcelableArray(NotificationCompat.EXTRA_MESSAGES);
        if (parcelableArray != null) {
            arrayList.addAll(q.b(parcelableArray));
        }
        Parcelable[] parcelableArray2 = bundle.getParcelableArray(NotificationCompat.EXTRA_HISTORIC_MESSAGES);
        if (parcelableArray2 != null) {
            this.e.addAll(q.b(parcelableArray2));
        }
        if (bundle.containsKey(NotificationCompat.EXTRA_IS_GROUP_CONVERSATION)) {
            this.h = Boolean.valueOf(bundle.getBoolean(NotificationCompat.EXTRA_IS_GROUP_CONVERSATION));
        }
    }
}
