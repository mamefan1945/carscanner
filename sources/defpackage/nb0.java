package defpackage;

import android.content.ContentProviderClient;
import android.content.ContentUris;
import android.content.Context;
import android.content.pm.PackageManager;
import android.content.pm.ProviderInfo;
import android.content.pm.Signature;
import android.content.res.Resources;
import android.database.Cursor;
import android.graphics.Typeface;
import android.net.Uri;
import android.os.Build;
import android.os.RemoteException;
import android.util.Log;
import androidx.tracing.Trace;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collection;
import java.util.Collections;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class nb0 {
    public static final vu0 a = new vu0(2);
    public static final kb0 b = new kb0((byte) 0);

    public static ac0 a(Context context, List list) {
        String str;
        Typeface typefaceC;
        Trace.beginSection("FontProvider.getFontFamilyResult");
        try {
            ArrayList arrayList = new ArrayList();
            for (int i = 0; i < list.size(); i++) {
                ob0 ob0Var = (ob0) list.get(i);
                if (Build.VERSION.SDK_INT < 31 || (typefaceC = g72.c((str = ob0Var.e))) == null || g72.d(typefaceC) == null) {
                    ProviderInfo providerInfoB = b(context.getPackageManager(), ob0Var, context.getResources());
                    if (providerInfoB == null) {
                        return new ac0();
                    }
                    arrayList.add(c(context, ob0Var, providerInfoB.authority));
                } else {
                    arrayList.add(new bc0[]{new bc0(str, ob0Var.f)});
                }
            }
            return new ac0(arrayList);
        } finally {
            Trace.endSection();
        }
    }

    public static ProviderInfo b(PackageManager packageManager, ob0 ob0Var, Resources resources) {
        kb0 kb0Var = b;
        vu0 vu0Var = a;
        Trace.beginSection("FontProvider.getProvider");
        try {
            List listB = ob0Var.d;
            String str = ob0Var.a;
            String str2 = ob0Var.b;
            if (listB == null) {
                listB = zb0.b(resources, 0);
            }
            mb0 mb0Var = new mb0();
            mb0Var.a = str;
            mb0Var.b = str2;
            mb0Var.c = listB;
            ProviderInfo providerInfo = (ProviderInfo) vu0Var.c(mb0Var);
            if (providerInfo != null) {
                Trace.endSection();
                return providerInfo;
            }
            ProviderInfo providerInfoResolveContentProvider = packageManager.resolveContentProvider(str, 0);
            if (providerInfoResolveContentProvider == null) {
                throw new PackageManager.NameNotFoundException("No package found for authority: " + str);
            }
            if (!providerInfoResolveContentProvider.packageName.equals(str2)) {
                throw new PackageManager.NameNotFoundException("Found content provider " + str + ", but package was not " + str2);
            }
            Signature[] signatureArr = packageManager.getPackageInfo(providerInfoResolveContentProvider.packageName, 64).signatures;
            ArrayList arrayList = new ArrayList();
            for (Signature signature : signatureArr) {
                arrayList.add(signature.toByteArray());
            }
            Collections.sort(arrayList, kb0Var);
            for (int i = 0; i < listB.size(); i++) {
                ArrayList arrayList2 = new ArrayList((Collection) listB.get(i));
                Collections.sort(arrayList2, kb0Var);
                if (arrayList.size() == arrayList2.size()) {
                    int i2 = 0;
                    while (true) {
                        if (i2 >= arrayList.size()) {
                            vu0Var.d(mb0Var, providerInfoResolveContentProvider);
                            Trace.endSection();
                            return providerInfoResolveContentProvider;
                        }
                        if (!Arrays.equals((byte[]) arrayList.get(i2), (byte[]) arrayList2.get(i2))) {
                            break;
                        }
                        i2++;
                    }
                }
            }
            Trace.endSection();
            return null;
        } catch (Throwable th) {
            Trace.endSection();
            throw th;
        }
    }

    /* JADX WARN: Code duplicated, block: B:23:0x009e  */
    /* JADX WARN: Code duplicated, block: B:47:0x0102  */
    /* JADX WARN: Code duplicated, block: B:49:0x0105 A[Catch: all -> 0x010c, TryCatch #4 {all -> 0x010c, blocks: (B:40:0x00c8, B:42:0x00cd, B:44:0x00d3, B:45:0x00fc, B:49:0x0105, B:54:0x0113, B:57:0x011e, B:61:0x0134, B:65:0x0140, B:69:0x014b, B:59:0x0129), top: B:93:0x00c8 }] */
    /* JADX WARN: Code duplicated, block: B:52:0x010f  */
    /* JADX WARN: Code duplicated, block: B:54:0x0113 A[Catch: all -> 0x010c, TryCatch #4 {all -> 0x010c, blocks: (B:40:0x00c8, B:42:0x00cd, B:44:0x00d3, B:45:0x00fc, B:49:0x0105, B:54:0x0113, B:57:0x011e, B:61:0x0134, B:65:0x0140, B:69:0x014b, B:59:0x0129), top: B:93:0x00c8 }] */
    /* JADX WARN: Code duplicated, block: B:55:0x011a  */
    /* JADX WARN: Code duplicated, block: B:57:0x011e A[Catch: all -> 0x010c, TryCatch #4 {all -> 0x010c, blocks: (B:40:0x00c8, B:42:0x00cd, B:44:0x00d3, B:45:0x00fc, B:49:0x0105, B:54:0x0113, B:57:0x011e, B:61:0x0134, B:65:0x0140, B:69:0x014b, B:59:0x0129), top: B:93:0x00c8 }] */
    /* JADX WARN: Code duplicated, block: B:59:0x0129 A[Catch: all -> 0x010c, TryCatch #4 {all -> 0x010c, blocks: (B:40:0x00c8, B:42:0x00cd, B:44:0x00d3, B:45:0x00fc, B:49:0x0105, B:54:0x0113, B:57:0x011e, B:61:0x0134, B:65:0x0140, B:69:0x014b, B:59:0x0129), top: B:93:0x00c8 }] */
    /* JADX WARN: Code duplicated, block: B:61:0x0134 A[Catch: all -> 0x010c, TryCatch #4 {all -> 0x010c, blocks: (B:40:0x00c8, B:42:0x00cd, B:44:0x00d3, B:45:0x00fc, B:49:0x0105, B:54:0x0113, B:57:0x011e, B:61:0x0134, B:65:0x0140, B:69:0x014b, B:59:0x0129), top: B:93:0x00c8 }] */
    /* JADX WARN: Code duplicated, block: B:63:0x013b  */
    /* JADX WARN: Code duplicated, block: B:68:0x0149  */
    /* JADX WARN: Code duplicated, block: B:72:0x015b A[Catch: all -> 0x017d, TRY_ENTER, TryCatch #5 {all -> 0x017d, blocks: (B:3:0x000d, B:5:0x0042, B:72:0x015b, B:73:0x015e, B:81:0x0176, B:82:0x0179, B:83:0x017c, B:6:0x0048), top: B:95:0x000d }] */
    public static bc0[] c(Context context, ob0 ob0Var, String str) {
        Cursor cursorQuery;
        String[] strArr;
        int columnIndex;
        int columnIndex2;
        int columnIndex3;
        int columnIndex4;
        int columnIndex5;
        int columnIndex6;
        int i;
        int i2;
        Uri uriWithAppendedId;
        int i3;
        boolean z;
        Trace.beginSection("FontProvider.query");
        try {
            ArrayList arrayList = new ArrayList();
            Uri uriBuild = new Uri.Builder().scheme("content").authority(str).build();
            Uri uriBuild2 = new Uri.Builder().scheme("content").authority(str).appendPath("file").build();
            int i4 = 0;
            lb0 lb0Var = Build.VERSION.SDK_INT < 24 ? new lb0(context, uriBuild, (byte) 0) : new lb0(context, uriBuild, (byte) 1);
            try {
                String[] strArr2 = {"_id", "file_id", "font_ttc_index", "font_variation_settings", "font_weight", "font_italic", "result_code"};
                Trace.beginSection("ContentQueryWrapper.query");
                try {
                    String str2 = ob0Var.f;
                    String str3 = ob0Var.c;
                    if (str2 == null) {
                        strArr = new String[]{str3};
                        break;
                    }
                    int length = str2.length();
                    int iCharCount = 0;
                    while (true) {
                        if (iCharCount >= length) {
                            strArr = new String[]{str3};
                            break;
                        }
                        int iCodePointAt = str2.codePointAt(iCharCount);
                        if (!Character.isWhitespace(iCodePointAt)) {
                            strArr = new String[]{str3, "VF"};
                            break;
                        }
                        iCharCount += Character.charCount(iCodePointAt);
                    }
                    String[] strArr3 = strArr;
                    switch (lb0Var.a) {
                        case 0:
                            ContentProviderClient contentProviderClient = lb0Var.b;
                            if (contentProviderClient == null) {
                                cursorQuery = null;
                            } else {
                                try {
                                    cursorQuery = contentProviderClient.query(uriBuild, strArr2, "query = ?", strArr3, null, null);
                                } catch (RemoteException e) {
                                    Log.w("FontsProvider", "Unable to query the content provider", e);
                                    cursorQuery = null;
                                }
                            }
                            try {
                                Trace.endSection();
                                if (cursorQuery != null && cursorQuery.getCount() > 0) {
                                    columnIndex = cursorQuery.getColumnIndex("result_code");
                                    arrayList = new ArrayList();
                                    columnIndex2 = cursorQuery.getColumnIndex("_id");
                                    columnIndex3 = cursorQuery.getColumnIndex("file_id");
                                    columnIndex4 = cursorQuery.getColumnIndex("font_ttc_index");
                                    columnIndex5 = cursorQuery.getColumnIndex("font_weight");
                                    columnIndex6 = cursorQuery.getColumnIndex("font_italic");
                                    while (cursorQuery.moveToNext()) {
                                        if (columnIndex != -1) {
                                            i = cursorQuery.getInt(columnIndex);
                                        } else {
                                            i = i4;
                                        }
                                        if (columnIndex4 != -1) {
                                            i2 = cursorQuery.getInt(columnIndex4);
                                        } else {
                                            i2 = i4;
                                        }
                                        if (columnIndex3 == -1) {
                                            uriWithAppendedId = ContentUris.withAppendedId(uriBuild, cursorQuery.getLong(columnIndex2));
                                        } else {
                                            uriWithAppendedId = ContentUris.withAppendedId(uriBuild2, cursorQuery.getLong(columnIndex3));
                                        }
                                        Uri uri = uriWithAppendedId;
                                        if (columnIndex5 != -1) {
                                            i3 = cursorQuery.getInt(columnIndex5);
                                        } else {
                                            i3 = 400;
                                        }
                                        int i5 = i3;
                                        if (columnIndex6 == -1 && cursorQuery.getInt(columnIndex6) == 1) {
                                            z = true;
                                        } else {
                                            z = false;
                                        }
                                        arrayList.add(new bc0(uri, i2, i5, z, ob0Var.f, i));
                                        i4 = 0;
                                        break;
                                    }
                                }
                                if (cursorQuery != null) {
                                    cursorQuery.close();
                                }
                                lb0Var.a();
                                bc0[] bc0VarArr = (bc0[]) arrayList.toArray(new bc0[0]);
                                Trace.endSection();
                                return bc0VarArr;
                            } catch (Throwable th) {
                                th = th;
                                if (cursorQuery != null) {
                                    cursorQuery.close();
                                }
                                lb0Var.a();
                                throw th;
                            }
                        default:
                            ContentProviderClient contentProviderClient2 = lb0Var.b;
                            if (contentProviderClient2 != null) {
                                try {
                                    cursorQuery = contentProviderClient2.query(uriBuild, strArr2, "query = ?", strArr3, null, null);
                                } catch (RemoteException e2) {
                                    Log.w("FontsProvider", "Unable to query the content provider", e2);
                                    cursorQuery = null;
                                }
                                break;
                            } else {
                                cursorQuery = null;
                            }
                            Trace.endSection();
                            if (cursorQuery != null) {
                                columnIndex = cursorQuery.getColumnIndex("result_code");
                                arrayList = new ArrayList();
                                columnIndex2 = cursorQuery.getColumnIndex("_id");
                                columnIndex3 = cursorQuery.getColumnIndex("file_id");
                                columnIndex4 = cursorQuery.getColumnIndex("font_ttc_index");
                                columnIndex5 = cursorQuery.getColumnIndex("font_weight");
                                columnIndex6 = cursorQuery.getColumnIndex("font_italic");
                                while (cursorQuery.moveToNext()) {
                                    if (columnIndex != -1) {
                                        i = cursorQuery.getInt(columnIndex);
                                    } else {
                                        i = i4;
                                    }
                                    if (columnIndex4 != -1) {
                                        i2 = cursorQuery.getInt(columnIndex4);
                                    } else {
                                        i2 = i4;
                                    }
                                    if (columnIndex3 == -1) {
                                        uriWithAppendedId = ContentUris.withAppendedId(uriBuild, cursorQuery.getLong(columnIndex2));
                                    } else {
                                        uriWithAppendedId = ContentUris.withAppendedId(uriBuild2, cursorQuery.getLong(columnIndex3));
                                    }
                                    Uri uri2 = uriWithAppendedId;
                                    if (columnIndex5 != -1) {
                                        i3 = cursorQuery.getInt(columnIndex5);
                                    } else {
                                        i3 = 400;
                                    }
                                    int i6 = i3;
                                    if (columnIndex6 == -1) {
                                        z = false;
                                    } else {
                                        z = false;
                                    }
                                    arrayList.add(new bc0(uri2, i2, i6, z, ob0Var.f, i));
                                    i4 = 0;
                                    break;
                                }
                            }
                            if (cursorQuery != null) {
                                cursorQuery.close();
                            }
                            lb0Var.a();
                            bc0[] bc0VarArr2 = (bc0[]) arrayList.toArray(new bc0[0]);
                            Trace.endSection();
                            return bc0VarArr2;
                    }
                } catch (Throwable th2) {
                    Trace.endSection();
                    throw th2;
                }
            } catch (Throwable th3) {
                th = th3;
                cursorQuery = null;
            }
        } catch (Throwable th4) {
            Trace.endSection();
            throw th4;
        }
    }
}
