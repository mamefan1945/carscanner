package androidx.core.view;

import android.content.ClipData;
import android.content.ClipDescription;
import android.net.Uri;
import android.os.Build;
import android.os.Bundle;
import android.util.Pair;
import android.view.ContentInfo;
import androidx.core.util.Predicate;
import defpackage.f3;
import defpackage.gv0;
import defpackage.ks;
import defpackage.ls;
import defpackage.m2;
import defpackage.ms;
import java.util.ArrayList;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ContentInfoCompat {
    public static final int FLAG_CONVERT_TO_PLAIN_TEXT = 1;
    public static final int SOURCE_APP = 0;
    public static final int SOURCE_AUTOFILL = 4;
    public static final int SOURCE_CLIPBOARD = 1;
    public static final int SOURCE_DRAG_AND_DROP = 3;
    public static final int SOURCE_INPUT_METHOD = 2;
    public static final int SOURCE_PROCESS_TEXT = 5;
    public final ms a;

    public ContentInfoCompat(ms msVar) {
        this.a = msVar;
    }

    public static ClipData a(ClipDescription clipDescription, ArrayList arrayList) {
        ClipData clipData = new ClipData(new ClipDescription(clipDescription), (ClipData.Item) arrayList.get(0));
        for (int i = 1; i < arrayList.size(); i++) {
            clipData.addItem((ClipData.Item) arrayList.get(i));
        }
        return clipData;
    }

    public static ContentInfoCompat toContentInfoCompat(ContentInfo contentInfo) {
        return new ContentInfoCompat(new gv0(contentInfo));
    }

    public ClipData getClip() {
        return this.a.d();
    }

    public Bundle getExtras() {
        return this.a.getExtras();
    }

    public int getFlags() {
        return this.a.getFlags();
    }

    public Uri getLinkUri() {
        return this.a.b();
    }

    public int getSource() {
        return this.a.p();
    }

    public Pair<ContentInfoCompat, ContentInfoCompat> partition(Predicate<ClipData.Item> predicate) {
        ks gv0Var;
        ks gv0Var2;
        ClipData clipDataD = this.a.d();
        if (clipDataD.getItemCount() == 1) {
            boolean zTest = predicate.test(clipDataD.getItemAt(0));
            ContentInfoCompat contentInfoCompat = zTest ? this : null;
            if (zTest) {
                this = null;
            }
            return Pair.create(contentInfoCompat, this);
        }
        Pair<ClipData, ClipData> pairPartition = partition(clipDataD, predicate);
        if (pairPartition.first == null) {
            return Pair.create(null, this);
        }
        if (pairPartition.second == null) {
            return Pair.create(this, null);
        }
        int i = Build.VERSION.SDK_INT;
        if (i >= 31) {
            gv0Var = new gv0(this);
        } else {
            ls lsVar = new ls();
            lsVar.b = getClip();
            lsVar.c = getSource();
            lsVar.d = getFlags();
            lsVar.e = getLinkUri();
            lsVar.f = getExtras();
            gv0Var = lsVar;
        }
        gv0Var.j((ClipData) pairPartition.first);
        ContentInfoCompat contentInfoCompatBuild = gv0Var.build();
        if (i >= 31) {
            gv0Var2 = new gv0(this);
        } else {
            ls lsVar2 = new ls();
            lsVar2.b = getClip();
            lsVar2.c = getSource();
            lsVar2.d = getFlags();
            lsVar2.e = getLinkUri();
            lsVar2.f = getExtras();
            gv0Var2 = lsVar2;
        }
        gv0Var2.j((ClipData) pairPartition.second);
        return Pair.create(contentInfoCompatBuild, gv0Var2.build());
    }

    public ContentInfo toContentInfo() {
        ContentInfo contentInfoN = this.a.n();
        Objects.requireNonNull(contentInfoN);
        return f3.l(contentInfoN);
    }

    public final String toString() {
        return this.a.toString();
    }

    public static Pair<ClipData, ClipData> partition(ClipData clipData, Predicate<ClipData.Item> predicate) {
        ArrayList arrayList = null;
        ArrayList arrayList2 = null;
        for (int i = 0; i < clipData.getItemCount(); i++) {
            ClipData.Item itemAt = clipData.getItemAt(i);
            if (predicate.test(itemAt)) {
                if (arrayList == null) {
                    arrayList = new ArrayList();
                }
                arrayList.add(itemAt);
            } else {
                if (arrayList2 == null) {
                    arrayList2 = new ArrayList();
                }
                arrayList2.add(itemAt);
            }
        }
        if (arrayList == null) {
            return Pair.create(null, clipData);
        }
        if (arrayList2 == null) {
            return Pair.create(clipData, null);
        }
        return Pair.create(a(clipData.getDescription(), arrayList), a(clipData.getDescription(), arrayList2));
    }

    public static Pair<ContentInfo, ContentInfo> partition(ContentInfo contentInfo, java.util.function.Predicate<ClipData.Item> predicate) {
        return m2.e(contentInfo, predicate);
    }
}
