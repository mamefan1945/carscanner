package defpackage;

import android.content.ClipData;
import android.net.Uri;
import android.os.Bundle;
import android.view.ContentInfo;
import androidx.core.view.ContentInfoCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ls implements ks, ms {
    public final /* synthetic */ byte a = 0;
    public ClipData b;
    public int c;
    public int d;
    public Uri e;
    public Bundle f;

    public ls(ls lsVar) {
        ClipData clipData = lsVar.b;
        clipData.getClass();
        this.b = clipData;
        int i = lsVar.c;
        nc1.c(i, 5, "source");
        this.c = i;
        int i2 = lsVar.d;
        if ((i2 & 1) == i2) {
            this.d = i2;
            this.e = lsVar.e;
            this.f = lsVar.f;
            return;
        }
        throw new IllegalArgumentException("Requested flags 0x" + Integer.toHexString(i2) + ", but only 0x" + Integer.toHexString(1) + " are allowed");
    }

    @Override // defpackage.ks
    public void a(int i) {
        this.d = i;
    }

    @Override // defpackage.ms
    public Uri b() {
        return this.e;
    }

    @Override // defpackage.ks
    public ContentInfoCompat build() {
        return new ContentInfoCompat(new ls(this));
    }

    @Override // defpackage.ms
    public ClipData d() {
        return this.b;
    }

    @Override // defpackage.ms
    public Bundle getExtras() {
        return this.f;
    }

    @Override // defpackage.ms
    public int getFlags() {
        return this.d;
    }

    @Override // defpackage.ks
    public void h(Uri uri) {
        this.e = uri;
    }

    @Override // defpackage.ks
    public void j(ClipData clipData) {
        this.b = clipData;
    }

    @Override // defpackage.ms
    public ContentInfo n() {
        return null;
    }

    @Override // defpackage.ms
    public int p() {
        return this.c;
    }

    @Override // defpackage.ks
    public void setExtras(Bundle bundle) {
        this.f = bundle;
    }

    public String toString() {
        String strValueOf;
        String str;
        switch (this.a) {
            case 1:
                Uri uri = this.e;
                StringBuilder sb = new StringBuilder("ContentInfoCompat{clip=");
                sb.append(this.b.getDescription());
                sb.append(", source=");
                int i = this.c;
                if (i == 0) {
                    strValueOf = "SOURCE_APP";
                } else if (i == 1) {
                    strValueOf = "SOURCE_CLIPBOARD";
                } else if (i == 2) {
                    strValueOf = "SOURCE_INPUT_METHOD";
                } else if (i == 3) {
                    strValueOf = "SOURCE_DRAG_AND_DROP";
                } else if (i != 4) {
                    strValueOf = i != 5 ? String.valueOf(i) : "SOURCE_PROCESS_TEXT";
                } else {
                    strValueOf = "SOURCE_AUTOFILL";
                }
                sb.append(strValueOf);
                sb.append(", flags=");
                int i2 = this.d;
                sb.append((i2 & 1) != 0 ? "FLAG_CONVERT_TO_PLAIN_TEXT" : String.valueOf(i2));
                if (uri == null) {
                    str = "";
                } else {
                    str = ", hasLinkUri(" + uri.toString().length() + ")";
                }
                sb.append(str);
                return b2.s(sb, this.f != null ? ", hasExtras" : "", "}");
            default:
                return super.toString();
        }
    }

    public /* synthetic */ ls() {
    }
}
