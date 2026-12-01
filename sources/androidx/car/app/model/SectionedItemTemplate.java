package androidx.car.app.model;

import defpackage.d2;
import defpackage.jj1;
import defpackage.yj;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@yj
public final class SectionedItemTemplate implements Template {
    private final List<Action> mActions;
    private final Header mHeader;
    private final boolean mIsAlphabeticalIndexingAllowed;
    private final boolean mIsLoading;
    private final List<Section<?>> mSections;

    private SectionedItemTemplate(Builder builder) {
        this.mSections = Collections.unmodifiableList(builder.a);
        this.mActions = Collections.unmodifiableList(builder.b);
        this.mHeader = builder.c;
        this.mIsLoading = builder.d;
        this.mIsAlphabeticalIndexingAllowed = builder.e;
    }

    public boolean equals(Object obj) {
        if (obj == null) {
            return false;
        }
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof SectionedItemTemplate)) {
            return false;
        }
        SectionedItemTemplate sectionedItemTemplate = (SectionedItemTemplate) obj;
        return Objects.equals(this.mSections, sectionedItemTemplate.mSections) && Objects.equals(this.mActions, sectionedItemTemplate.mActions) && Objects.equals(this.mHeader, sectionedItemTemplate.mHeader) && this.mIsLoading == sectionedItemTemplate.mIsLoading && this.mIsAlphabeticalIndexingAllowed == sectionedItemTemplate.mIsAlphabeticalIndexingAllowed;
    }

    public List<Action> getActions() {
        return this.mActions;
    }

    public Header getHeader() {
        return this.mHeader;
    }

    public List<Section<?>> getSections() {
        return this.mSections;
    }

    public int hashCode() {
        return Objects.hash(this.mSections, this.mActions, this.mHeader, Boolean.valueOf(this.mIsLoading), Boolean.valueOf(this.mIsAlphabeticalIndexingAllowed));
    }

    public boolean isAlphabeticalIndexingAllowed() {
        return this.mIsAlphabeticalIndexingAllowed;
    }

    public boolean isLoading() {
        return this.mIsLoading;
    }

    public String toString() {
        return "SectionedItemTemplate";
    }

    private SectionedItemTemplate() {
        List list = Collections.EMPTY_LIST;
        this.mSections = list;
        this.mActions = list;
        this.mHeader = null;
        this.mIsLoading = false;
        this.mIsAlphabeticalIndexingAllowed = false;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static final class Builder {
        public List a;
        public List b;
        public Header c;
        public boolean d;
        public boolean e;

        public Builder(SectionedItemTemplate sectionedItemTemplate) {
            this.a = new ArrayList();
            this.b = new ArrayList();
            this.c = null;
            this.d = false;
            this.e = false;
            this.a = sectionedItemTemplate.mSections;
            this.b = sectionedItemTemplate.mActions;
            this.c = sectionedItemTemplate.mHeader;
            this.d = sectionedItemTemplate.mIsLoading;
            this.e = sectionedItemTemplate.mIsAlphabeticalIndexingAllowed;
        }

        public Builder addAction(Action action) {
            ArrayList arrayList = new ArrayList(this.b);
            arrayList.add(action);
            d2.ACTIONS_CONSTRAINTS_FAB.a(arrayList);
            this.b.add(action);
            return this;
        }

        public Builder addSection(Section<?> section) {
            this.a.add(section);
            return this;
        }

        public SectionedItemTemplate build() {
            if (this.d && !this.a.isEmpty()) {
                jj1.h("A template cannot both be in a loading state and have sections added");
                return null;
            }
            for (Section section : this.a) {
                if (!(section instanceof RowSection) && !(section instanceof GridSection)) {
                    jj1.h("Only RowSections and GridSections are allowed in SectionedItemTemplate.");
                    return null;
                }
            }
            return new SectionedItemTemplate(this);
        }

        public Builder clearActions() {
            this.b.clear();
            return this;
        }

        public Builder clearSections() {
            this.a.clear();
            return this;
        }

        public Builder setActions(List<Action> list) {
            d2.ACTIONS_CONSTRAINTS_FAB.a(list);
            this.b = list;
            return this;
        }

        public Builder setAlphabeticalIndexingAllowed(boolean z) {
            this.e = z;
            return this;
        }

        public Builder setHeader(Header header) {
            this.c = header;
            return this;
        }

        public Builder setLoading(boolean z) {
            this.d = z;
            return this;
        }

        public Builder setSections(List<Section<?>> list) {
            this.a = list;
            return this;
        }

        public Builder() {
            this.a = new ArrayList();
            this.b = new ArrayList();
            this.c = null;
            this.d = false;
            this.e = false;
        }
    }
}
