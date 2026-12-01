package defpackage;

import android.database.Cursor;
import android.database.CursorWrapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bu extends CursorWrapper {
    public final /* synthetic */ String[] a;
    public final /* synthetic */ int[] b;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public bu(Cursor cursor, String[] strArr, int[] iArr) {
        super(cursor);
        this.a = strArr;
        this.b = iArr;
    }

    @Override // android.database.CursorWrapper, android.database.Cursor
    public final int getColumnIndex(String str) {
        str.getClass();
        String[] strArr = this.a;
        int length = strArr.length;
        int i = 0;
        int i2 = 0;
        while (i < length) {
            int i3 = i2 + 1;
            if (bz1.r(strArr[i], str, true)) {
                return this.b[i2];
            }
            i++;
            i2 = i3;
        }
        return super.getColumnIndex(str);
    }
}
