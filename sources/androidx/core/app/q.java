package androidx.core.app;

import android.app.Notification;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.os.Parcelable;
import defpackage.dx;
import defpackage.q71;
import defpackage.r71;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q {
    public final CharSequence a;
    public final long b;
    public final Person c;
    public final Bundle d = new Bundle();
    public String e;
    public Uri f;

    public q(CharSequence charSequence, long j, Person person) {
        this.a = charSequence;
        this.b = j;
        this.c = person;
    }

    public static Bundle[] a(ArrayList arrayList) {
        Bundle[] bundleArr = new Bundle[arrayList.size()];
        int size = arrayList.size();
        for (int i = 0; i < size; i++) {
            q qVar = (q) arrayList.get(i);
            Person person = qVar.c;
            Bundle bundle = new Bundle();
            CharSequence charSequence = qVar.a;
            if (charSequence != null) {
                bundle.putCharSequence("text", charSequence);
            }
            bundle.putLong("time", qVar.b);
            if (person != null) {
                bundle.putCharSequence("sender", person.getName());
                if (Build.VERSION.SDK_INT >= 28) {
                    bundle.putParcelable("sender_person", r71.a(person.toAndroidPerson()));
                } else {
                    bundle.putBundle("person", person.toBundle());
                }
            }
            String str = qVar.e;
            if (str != null) {
                bundle.putString("type", str);
            }
            Uri uri = qVar.f;
            if (uri != null) {
                bundle.putParcelable("uri", uri);
            }
            bundle.putBundle("extras", qVar.d);
            bundleArr[i] = bundle;
        }
        return bundleArr;
    }

    public static ArrayList b(Parcelable[] parcelableArr) {
        Person personBuild;
        ArrayList arrayList = new ArrayList(parcelableArr.length);
        for (Parcelable parcelable : parcelableArr) {
            if (parcelable instanceof Bundle) {
                Bundle bundle = (Bundle) parcelable;
                q qVar = null;
                try {
                    if (bundle.containsKey("text") && bundle.containsKey("time")) {
                        if (bundle.containsKey("person")) {
                            personBuild = Person.fromBundle(bundle.getBundle("person"));
                        } else if (!bundle.containsKey("sender_person") || Build.VERSION.SDK_INT < 28) {
                            personBuild = bundle.containsKey("sender") ? new Person.Builder().setName(bundle.getCharSequence("sender")).build() : null;
                        } else {
                            personBuild = Person.fromAndroidPerson(dx.d(bundle.getParcelable("sender_person")));
                        }
                        q qVar2 = new q(bundle.getCharSequence("text"), bundle.getLong("time"), personBuild);
                        if (bundle.containsKey("type") && bundle.containsKey("uri")) {
                            String string = bundle.getString("type");
                            Uri uri = (Uri) bundle.getParcelable("uri");
                            qVar2.e = string;
                            qVar2.f = uri;
                        }
                        if (bundle.containsKey("extras")) {
                            qVar2.d.putAll(bundle.getBundle("extras"));
                        }
                        qVar = qVar2;
                    }
                } catch (ClassCastException unused) {
                }
                if (qVar != null) {
                    arrayList.add(qVar);
                }
            }
        }
        return arrayList;
    }

    public final Notification.MessagingStyle.Message c() {
        Notification.MessagingStyle.Message messageA;
        int i = Build.VERSION.SDK_INT;
        long j = this.b;
        Person person = this.c;
        CharSequence charSequence = this.a;
        if (i >= 28) {
            messageA = r71.b(charSequence, j, person != null ? person.toAndroidPerson() : null);
        } else {
            messageA = q71.a(charSequence, j, person != null ? person.getName() : null);
        }
        String str = this.e;
        if (str != null) {
            q71.b(messageA, str, this.f);
        }
        if (i >= 28) {
            r71.c(messageA, this.d);
        }
        return messageA;
    }
}
