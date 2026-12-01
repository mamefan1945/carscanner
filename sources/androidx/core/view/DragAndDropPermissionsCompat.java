package androidx.core.view;

import android.app.Activity;
import android.os.Build;
import android.view.DragAndDropPermissions;
import android.view.DragEvent;
import defpackage.d1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class DragAndDropPermissionsCompat {
    public final DragAndDropPermissions a;

    public DragAndDropPermissionsCompat(DragAndDropPermissions dragAndDropPermissions) {
        this.a = dragAndDropPermissions;
    }

    public static DragAndDropPermissionsCompat request(Activity activity, DragEvent dragEvent) {
        DragAndDropPermissions dragAndDropPermissionsX;
        if (Build.VERSION.SDK_INT < 24 || (dragAndDropPermissionsX = d1.x(activity, dragEvent)) == null) {
            return null;
        }
        return new DragAndDropPermissionsCompat(dragAndDropPermissionsX);
    }

    public void release() {
        if (Build.VERSION.SDK_INT >= 24) {
            d1.w(this.a);
        }
    }
}
